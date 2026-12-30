using System.Text.Json;
using StarTrack.Proto;
using StarTrack.Server.Channels;
using StarTrack.Server.Persistence;

namespace StarTrack.Server.Game;

/// <summary>
/// The GM console bridge. The client's TitanConsole sends a slash command to the server as
/// `PlayerGmServerCmd(cmd, args)` and waits for `PlayerGmClientCmd(cmd, ret, inputs, outputs)`;
/// `PlayerGm.OnRecvServerGmCmd` then dispatches the `GmEvent` that `DungeonGlobalComponent` listens
/// on.
///
/// - `dgn enter &lt;instance&gt; &lt;section&gt;` is the test-only way into a dungeon: the console executes
///   the client-side `EnterGame`, which sends the normal ENTER_DUNGEON request this server answers.
///   It does not create a second entry path and does not bypass the section or AP gates.
/// - `item add &lt;bag&gt; &lt;item id&gt; &lt;count&gt;` is the Item tab's create button. The grant goes through
///   AddItem, the same funnel story rewards use, so a quartz becomes a loose cell, a star stone a
///   stone row, and a stack lands in the client bag its class names; the 145 push is what makes the
///   client's bag list show it. The bag argument is the console's own tab and does not route the
///   grant -- item class already decides that. The one exception is the 分队经验值+N rows (61..71):
///   they are reward-report tokens with no use action, so the same request pays N per copy through
///   GrantPlayerXp instead, which turns the Item tab into the team-level UI.
/// - `currency &lt;type&gt; &lt;amount&gt;` is the wallet top-up ItemTest uses. Types are the ones the wallet
///   renders: Cash 1, Mira 16 and the seven sepiths 32..38. CurrencySyncData seeds the sepiths at
///   zero because PlayerCurrency.HandleUpdateCmd drops a 513 that names a type the wallet lacks.
/// - `level exp &lt;amount&gt;` and `level lvup &lt;levels&gt;` are the command form of the same grant, for
///   exact exp or a whole-level jump when no UI path is wanted.
///
/// Everything else answers ret 0, which the client prints as COMMAND FAILURE.
///
/// The reply is unusual: the command word is a **string** bucket, the return code is
/// **uint32 bucket 0**, and the inputs/outputs are string buckets 1 and 2. That is why
/// <see cref="SyncChannels.Reply.StringBuckets"/> exists -- Json/Json2 only fill buckets 0 and 1.
/// </summary>
public sealed partial class GameSession
{
    /// <summary>
    /// The Item console's count field has no cap of its own, and AddItem raises quartz cells and
    /// star stones in a per-copy loop -- so the console's own order is bounded here.
    /// </summary>
    private const int GmItemGrantMax = 9999;

    /// <summary>UIRoleCreate clamps its count field to 1..20 before it sends.</summary>
    private const int GmRoleCreateMax = 20;

    /// <summary>The whole row-1 ladder from 1 to 100 costs ~46M, so one order can fill the track.</summary>
    private const int GmLevelExpMax = 100_000_000;

    public IReadOnlyList<SyncChannels.Reply> HandleGmRequest(RpcMessage rpc)
    {
        lock (_progress)
        {
            var cmd = rpc.JsonArgs(0).FirstOrDefault() ?? "";
            var args = rpc.JsonArgs(1).ToList();
            var frames = new List<SyncChannels.Reply>();
            var outputs = new List<string>();
            var ok = HandleGmCommand(cmd, args, frames, outputs);
            // The state push goes out before the console's own reply: the Item tab waits on the bag
            // event to play its success tween, and the operator reads the echoed result after it.
            frames.AddRange(TakeMasterQuartzBanners());
            frames.Add(new(RpcChannels.S2C_PlayerGm, ok ? 1u : 0u,
                StringBuckets: [[cmd], args.ToArray(), outputs.ToArray()]));
            return frames;
        }
    }

    private bool HandleGmCommand(string cmd, List<string> args, List<SyncChannels.Reply> frames,
        List<string> outputs)
    {
        switch (cmd)
        {
            case "dgn":
                return args.Count > 0 && args[0] is "enter" or "list" or "next" or "interact";
            case "item":
                return args.Count > 0 && args[0] == "remove"
                    ? GmItemRemove(args, frames, outputs)
                    : GmItemAdd(args, frames, outputs);
            case "currency":
                return GmCurrencyAdd(args, frames, outputs);
            case "bc":
                if (args.Count != 1)
                {
                    outputs.Add("usage: bc <amount>");
                    return false;
                }
                return GmCurrencyAdd(["1", args[0]], frames, outputs);
            case "identify":
                return GmIdentify(frames, outputs);
            case "role":
                return GmRole(args, frames, outputs);
            case "level":
                return GmLevel(args, frames, outputs);
            case "battle":
                return GmBattleStart(args, frames, outputs);
            case "skill":
                // PlayerBattle.OnGMCmd flips IsUnlimited locally before it sends; the ack only takes
                // the red COMMAND FAILURE off the console.
                outputs.Add("skill unlimited toggled client-side");
                return true;
            // These namespaces are client-side debug helpers: they print or call the subsystem's
            // normal RPCs from OnGMCmd before the server sees the command. Answering success only
            // keeps the console's log clean.
            case "team":
            case "guild":
            case "chat":
            case "ibo":
            case "notification":
                outputs.Add($"{cmd}: client-side");
                return true;
            default:
                outputs.Add($"unknown command: {cmd}");
                return false;
        }
    }

    private bool GmRole(List<string> args, List<SyncChannels.Reply> frames, List<string> outputs)
    {
        if (args.Count > 0 && args[0] == "create") return GmRoleCreate(args, frames, outputs);
        if (args.Count > 0 && args[0] == "lvup") return GmRoleLevel(args, frames, outputs);
        // `role`, `role <pid>` and `role mob <id> <lv>` only print RoleData client-side.
        outputs.Add("role info printed client-side");
        return true;
    }

    /// <summary>
    /// The Role tab's 创建 button: `role create &lt;design id&gt; &lt;count&gt;` (the client caps the count
    /// at 20). GrantRole is the same funnel story and gacha use, so the arrival frames, the orbment
    /// cells and the bag rows all come out exactly as a normal acquisition. The join banner and team
    /// order are deliberately left out: this is a test character, not a story join.
    /// </summary>
    private bool GmRoleCreate(List<string> args, List<SyncChannels.Reply> frames, List<string> outputs)
    {
        if (args.Count < 3 ||
            !int.TryParse(args[1], out var roleId) || !GmRoleUsable(roleId) ||
            !int.TryParse(args[2], out var count) || count is < 1 or > GmRoleCreateMax)
        {
            outputs.Add($"usage: role create <role id> <count 1-{GmRoleCreateMax}>");
            return false;
        }

        var before = _progress.OwnedRoles.ToHashSet();
        GrantRole(roleId, count, frames);
        // A card the 编成 guide would hold back has no 561 yet. The GM console is a test tool, so it
        // hands the card over now and drops it from the held set the guide's completion would use.
        foreach (var pid in _progress.OwnedRoles.Where(pid => !before.Contains(pid)).OrderBy(pid => pid))
            if (_heldRolePids.Remove(pid))
                AddRoleArrival(pid, frames, RoleCreateNormal);
        outputs.Add($"role {roleId} +{count}");
        return true;
    }

    /// <summary>
    /// Only a battle character the battle tables and growth kit can actually staff belongs in role
    /// create. The design table's faction-0 sheet also carries nonRegular material cards (咪西 etc.,
    /// used for training/awakening rather than combat) which have no craft kit and must stay
    /// dispatchable, plus story stand-ins with no battle row and rows whose craft group has no
    /// learnable skills; the client list now hides the latter and this guard keeps a console
    /// command from landing one anyway.
    /// </summary>
    private bool GmRoleUsable(int roleId)
    {
        if (!BattleTiming.HasRole(roleId)) return false;
        if (BattleTiming.NonRegular(roleId)) return true;
        var group = BattleTiming.CraftGroupOf(roleId);
        if (group == 0 || GrowthTables.RoleOf(roleId) is not { } meta) return false;
        return GrowthTables.OwnedSkills(group, meta.rarity, meta.avatar, _progress.CraftOf(group)).Count > 0;
    }

    /// <summary>
    /// The level bump UIRoleCreate sends after a 创建: `role lvup 2 &lt;pid&gt; &lt;delta&gt;`. The client's
    /// mode 2 is the only one it ever writes; the level walks straight to the requested rung and
    /// starts the new bar at 0, which is what the 563 card + 514 Level frame then render.
    /// </summary>
    private bool GmRoleLevel(List<string> args, List<SyncChannels.Reply> frames, List<string> outputs)
    {
        if (args.Count < 4 || args[0] != "lvup" || !int.TryParse(args[1], out var mode) || mode != 2 ||
            !int.TryParse(args[2], out var pid) || !int.TryParse(args[3], out var delta) || delta < 1)
        {
            outputs.Add("usage: role lvup 2 <pid> <levels>");
            return false;
        }
        if (!_progress.OwnedRoles.Contains(pid) ||
            !BattleTiming.HasRole(_progress.DesignOf(pid)) ||
            BattleTiming.LevelRowOfRole(_progress.DesignOf(pid)) == 0)
        {
            outputs.Add($"role {pid} is not a trainable character this account owns");
            return false;
        }

        var curve = BattleTiming.CurveOfRole(_progress.DesignOf(pid));
        var current = _progress.RoleLevel(pid);
        var target = Math.Min(current + delta, curve.LvMax);
        if (target <= current)
        {
            outputs.Add($"role {pid} is already at level {current} (max {curve.LvMax})");
            return false;
        }

        _progress.Roles[pid] = new PlayerProgress.RoleGrowth(pid, target, 0);
        CarnivalTables.Credit(_progress, CarnivalTables.Counter.RoleLevelUp, target - current);
        frames.Add(RoleCardFor(pid, RoleLvChange));
        frames.Add(new(RpcChannels.S2C_PlayerLevel, LevelUpdate, IntArgs: [0],
            Json: [JsonSerializer.Serialize(RoleLevelFrame(pid))]));
        outputs.Add($"role {pid} lv {current}->{target}");
        return true;
    }

    /// <summary>
    /// The account's own level track (LevelType.Player, the 分队等级 the top bar draws).
    /// `level exp` is the same grant a battle win or a type-5 reward pays; `level lvup` spends
    /// exactly the caps between the current rung and the target so the bar lands at 0, not on an
    /// arbitrary remainder. Both push the 513 Level frame and, when a rung was crossed, the AP
    /// refill frame the level-up banner waits for.
    /// </summary>
    private bool GmLevel(List<string> args, List<SyncChannels.Reply> frames, List<string> outputs)
    {
        if (args.Count < 2 || args[0] is not ("exp" or "lvup"))
        {
            outputs.Add("usage: level exp <amount> | level lvup <levels>");
            return false;
        }

        var curve = BattleTiming.Curve(AccountLevelCurve);
        if (_progress.PlayerLevel >= curve.LvMax)
        {
            outputs.Add($"level is already at max ({curve.LvMax})");
            return false;
        }

        if (args[0] == "exp")
        {
            if (!int.TryParse(args[1], out var amount) || amount is < 1 or > GmLevelExpMax)
            {
                outputs.Add($"usage: level exp <amount 1-{GmLevelExpMax}>");
                return false;
            }
            var leveled = GrantPlayerXp(amount);
            frames.Add(LevelReply());
            if (leveled) frames.Add(ActionEnergyUpdate());
            outputs.Add($"level {_progress.PlayerLevel} xp {_progress.PlayerXp} (exp +{amount})");
            return true;
        }

        if (!int.TryParse(args[1], out var levels) || levels < 1)
        {
            outputs.Add("usage: level lvup <levels>");
            return false;
        }
        var before = _progress.PlayerLevel;
        var target = (int)Math.Min((long)before + levels, curve.LvMax);
        long needed = -_progress.PlayerXp;
        for (var lv = before; lv < target; lv++) needed += curve.XpCap(lv);
        GrantPlayerXp((int)needed);
        frames.Add(LevelReply());
        frames.Add(ActionEnergyUpdate());
        outputs.Add($"level {before}->{_progress.PlayerLevel} xp {_progress.PlayerXp}");
        return true;
    }

    /// <summary>
    /// The 分队经验值+N reward-token rows (61..71). They have no use action, so the Item console's
    /// create button is the only client UI that can reach them; each copy is worth N experience.
    /// </summary>
    private static int GmTeamExpOf(int itemId) => itemId switch
    {
        61 or 62 => 250,
        63 => 600,
        64 => 1000,
        65 => 1350,
        66 => 1600,
        67 => 1800,
        68 => 2000,
        69 => 2200,
        70 => 2400,
        71 => 2500,
        _ => 0,
    };

    /// <summary>
    /// Saves written before the token path may still hold 分队经验值 stacks. They cannot be used,
    /// so pay every stack and drop it; AttachProgress runs this before the first sync, which then
    /// already carries the new level, experience and AP.
    /// </summary>
    internal void ConvertTeamExpTokens()
    {
        long gain = 0;
        var stacks = new List<int>();
        foreach (var (itemId, amount) in _progress.Items)
        {
            var value = GmTeamExpOf(itemId);
            if (value <= 0 || amount <= 0) continue;
            gain += (long)value * amount;
            stacks.Add(itemId);
        }
        if (stacks.Count == 0) return;
        foreach (var itemId in stacks) _progress.Items.Remove(itemId);
        GrantPlayerXp((int)Math.Min(gain, GmLevelExpMax));
    }

    private bool GmItemAdd(List<string> args, List<SyncChannels.Reply> frames, List<string> outputs)
    {
        if (args.Count < 4 || args[0] != "add" ||
            !int.TryParse(args[1], out var bag) || bag is < 1 or > BackpackRows.Count ||
            !int.TryParse(args[2], out var itemId) || itemId <= 0 ||
            !int.TryParse(args[3], out var amount) || amount is < 1 or > GmItemGrantMax)
        {
            outputs.Add($"usage: item add <bag 1-{BackpackRows.Count}> <item id> <count 1-{GmItemGrantMax}>");
            return false;
        }

        if (GmTeamExpOf(itemId) is var exp && exp > 0)
        {
            var gain = exp * amount;
            var curve = BattleTiming.Curve(AccountLevelCurve);
            if (_progress.PlayerLevel >= curve.LvMax)
            {
                outputs.Add($"level is already at max ({curve.LvMax})");
                return false;
            }
            var leveled = GrantPlayerXp(gain);
            frames.Add(LevelReply());
            if (leveled) frames.Add(ActionEnergyUpdate());
            // UIItemCreate plays its success tween on the 145, so this grant owes one even though
            // the bag itself does not gain a stack.
            frames.Add(BackpackReply());
            outputs.Add($"item {itemId} +{amount} -> 分队经验值 +{gain}");
            return true;
        }

        AddItem(itemId, amount);
        frames.Add(BackpackReply());
        outputs.Add($"item {itemId} +{amount}");
        return true;
    }

    private bool GmCurrencyAdd(List<string> args, List<SyncChannels.Reply> frames, List<string> outputs)
    {
        if (args.Count < 2 || !int.TryParse(args[0], out var type) ||
            type is not (1 or 16 or (>= 32 and <= 38)) ||
            !int.TryParse(args[1], out var amount) || amount < 1 ||
            // The wallet is int-typed, so a top-up that would wrap is refused instead of trusted.
            WalletBalance(type) > int.MaxValue - amount)
        {
            outputs.Add("usage: currency <1|16|32-38> <amount>");
            return false;
        }

        AddCurrency(type, amount);
        frames.Add(CurrencyReply(type));
        outputs.Add($"currency {type} +{amount}");
        return true;
    }

    /// <summary>
    /// `item remove &lt;id&gt; &lt;count&gt;`: the cleanup half of the Item tab. AddItem already knows the
    /// three stores (stack, loose quartz cell, star stone), so a negative amount removes from the same
    /// one the grant would have landed in; the count is checked first so a partial removal is never
    /// reported as the whole order.
    /// </summary>
    private bool GmItemRemove(List<string> args, List<SyncChannels.Reply> frames, List<string> outputs)
    {
        if (args.Count < 3 ||
            !int.TryParse(args[1], out var itemId) || itemId <= 0 ||
            !int.TryParse(args[2], out var count) || count is < 1 or > GmItemGrantMax)
        {
            outputs.Add($"usage: item remove <item id> <count 1-{GmItemGrantMax}>");
            return false;
        }
        var have = GmItemCount(itemId);
        if (have < count)
        {
            outputs.Add($"item {itemId}: only {have} held");
            return false;
        }

        AddItem(itemId, -count);
        frames.Add(BackpackReply());
        outputs.Add($"item {itemId} -{count}");
        return true;
    }

    private int GmItemCount(int itemId)
    {
        if (OrbmentTables.QuartzForItem(itemId) is not null)
            return _progress.QuartzCells.Values.Count(cell =>
                cell.ItemId == itemId && cell.Bag == OrbmentTables.LooseQuartzBag);
        if (StarStoneTables.DesignOfItem(itemId) is not null)
            return _progress.StarStones.Values.Count(stone => stone.ItemId == itemId);
        return _progress.Items.GetValueOrDefault(itemId);
    }

    /// <summary>
    /// `identify`: opens every remains-class stack in the bag through the same handler the 鉴定 panel
    /// uses, so currency/items/roles and the consume push all follow the production path. Useful when
    /// a GM grant filled the bag with boxes and the panel is not open.
    /// </summary>
    private bool GmIdentify(List<SyncChannels.Reply> frames, List<string> outputs)
    {
        var stacks = _progress.Items.Count(pair =>
            pair.Value > 0 && IdentifyTables.ContainerFor(pair.Key) is not null);
        if (stacks == 0)
        {
            outputs.Add("identify: nothing to open");
            return false;
        }

        frames.AddRange(Identify());
        outputs.Add($"identify: opened {stacks} stack(s)");
        return true;
    }

    // ---- GM 控制台「存档」页：save list / put / load / del -----------------------------------
    // 和上面那些同步 GM 命令不同，这几个要读写 save_snapshot 表，所以是 async，由 GmChannel.Handle
    // 在消息批处理的 account gate 里直接 await。它们不能走 PlayerProgressStore 里带 gate 的公开
    // 方法（CaptureSnapshotAsync / RestoreSnapshotAsync），那会在同一条连接自己刚拿到的 gate 上
    // 自锁；store 另外给了 *UnderGateAsync 版本，前提就是调用方已经拿着 gate。

    private const int GmSaveLabelMax = 32;

    /// <summary>`save ...` 的入口：返回一条 S2C_PlayerGm（命令字、成功码、入参、输出）。</summary>
    public async Task<IReadOnlyList<SyncChannels.Reply>> HandleGmSaveRequestAsync(
        string cmd, List<string> args, CancellationToken ct)
    {
        var outputs = new List<string>();
        var ok = false;
        try
        {
            ok = await GmSaveAsync(args, outputs, ct).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            outputs.Add("save failed: " + ex.Message);
        }
        return
        [
            new(RpcChannels.S2C_PlayerGm, ok ? 1u : 0u,
                StringBuckets: [[cmd], args.ToArray(), outputs.ToArray()]),
        ];
    }

    private async Task<bool> GmSaveAsync(List<string> args, List<string> outputs, CancellationToken ct)
    {
        if (_progressStore is null)
        {
            outputs.Add("save: this session has no progress store");
            return false;
        }
        var sub = args.Count > 0 ? args[0] : "";
        switch (sub)
        {
            case "list":
            {
                var marks = await _progressStore.ListMarksAsync(Account, ct).ConfigureAwait(false);
                outputs.Add("count=" + marks.Count);
                foreach (var mark in marks) outputs.Add(GmSaveWire(mark));
                return true;
            }
            case "put":
            {
                var label = args.Count > 1 ? args[1].Trim() : "";
                if (label.Length == 0)
                {
                    outputs.Add("usage: save put <label>");
                    return false;
                }
                if (label.Length > GmSaveLabelMax) label = label.Substring(0, GmSaveLabelMax);
                var row = await _progressStore.PutMarkUnderGateAsync(Account, label, ct).ConfigureAwait(false);
                outputs.Add(GmSaveWire(row));
                return true;
            }
            case "load":
            {
                if (args.Count < 2)
                {
                    outputs.Add("usage: save load <label|id>");
                    return false;
                }
                var mark = await FindGmSaveAsync(args[1], ct).ConfigureAwait(false);
                if (mark is null)
                {
                    outputs.Add($"save '{args[1]}' not found");
                    return false;
                }
                var error = await _progressStore.LoadMarkUnderGateAsync(Account, mark.Id, ct).ConfigureAwait(false);
                if (error is not null)
                {
                    outputs.Add(error);
                    return false;
                }
                outputs.Add($"loaded {GmSaveWire(mark)}");
                return true;
            }
            case "del":
            {
                if (args.Count < 2)
                {
                    outputs.Add("usage: save del <label|id>");
                    return false;
                }
                var mark = await FindGmSaveAsync(args[1], ct).ConfigureAwait(false);
                if (mark is null)
                {
                    outputs.Add($"save '{args[1]}' not found");
                    return false;
                }
                var removed = await _progressStore.DeleteMarkAsync(Account, mark.Id, ct).ConfigureAwait(false);
                outputs.Add(removed ? $"deleted {GmSaveWire(mark)}" : "delete failed");
                return removed;
            }
            case "export":
            {
                var path = await _progressStore.ExportTransferUnderGateAsync(Account, ct).ConfigureAwait(false);
                outputs.Add(path);
                return true;
            }
            case "import":
            {
                var fileName = args.Count > 1 ? args[1] : null;
                var (ok, message) = await _progressStore.ImportTransferUnderGateAsync(Account, fileName, ct).ConfigureAwait(false);
                outputs.Add(message);
                return ok;
            }
            default:
                outputs.Add("usage: save list | save put <label> | save load <label|id> | save del <label|id> | save export | save import [file]");
                return false;
        }
    }

    /// <summary>`#id` 按 id 找；否则按 label 找最新的一条（列表本身是最新在前）。</summary>
    private async Task<SaveSnapshotRow?> FindGmSaveAsync(string key, CancellationToken ct)
    {
        var marks = await _progressStore!.ListMarksAsync(Account, ct).ConfigureAwait(false);
        if (key.StartsWith('#'))
        {
            if (!long.TryParse(key.AsSpan(1), out var id)) return null;
            foreach (var m in marks) if (m.Id == id) return m;
            return null;
        }
        foreach (var m in marks) if (string.Equals(m.Label, key, StringComparison.Ordinal)) return m;
        return null;
    }

    /// <summary>一条 mark 的线上格式：`#id|label|createdAt|level|quests|roles|readable`。</summary>
    private static string GmSaveWire(SaveSnapshotRow mark) =>
        $"#{mark.Id}|{mark.Label}|{mark.CreatedAt}|{mark.PlayerLevel}|{mark.QuestCount}|{mark.RoleCount}|{(mark.Readable ? 1 : 0)}";
}
