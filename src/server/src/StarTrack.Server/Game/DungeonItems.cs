namespace StarTrack.Server.Game;

/// <summary>
/// The consumables a dungeon backpack may use (<c>item</c> rows class 2 = 消耗品, action 3 =
/// ConsumeType.Skill, which is the only branch the client's dungeon BackpackMenu offers a 使用 button
/// for) and the effect each has on the dungeon party's tracked HP/EP. Numbers are lifted from the
/// item rows' own note text (回复药 30002 +300 HP, 中回复药 30003 +1000, 大回复药 30004 +3000, EP回复Ⅰ/Ⅱ
/// +50/+200, 复苏药/圣灵药/还魂粉 revive with 200/1000/50% HP, the 面包 series +500..+2500 HP, 罐装果汁
/// +200 HP, 罐装咖啡 +250 HP, 樱花茶 +10% HP, 樱花保养面膜 +150 EP, 樱花虾炒饭 +20% HP and +50 EP).
///
/// A dungeon run has no status ailments, no CP pool and no buff rounds, so a row whose text is only
/// a cure / morale / buff (解毒药, 能量回复, 盐渍樱花, ...) has no effect here: the handler refuses it
/// with the client's own 「此道具无法使用」 errno rather than charging the player for nothing.
/// </summary>
public static class DungeonItems
{
    public sealed record Effect(string Name, int Hp = 0, int HpPercent = 0, int Ep = 0, bool Revive = false);

    private static readonly Dictionary<int, Effect> Effects = new()
    {
        [30002] = new("回复药", Hp: 300),
        [30003] = new("中回复药", Hp: 1000),
        [30004] = new("大回复药", Hp: 3000),
        [30005] = new("EP回复Ⅰ", Ep: 50),
        [30006] = new("EP回复Ⅱ", Ep: 200),
        [30007] = new("复苏药", Hp: 200, Revive: true),
        [30008] = new("圣灵药", Hp: 1000, Revive: true),
        [30009] = new("还魂粉", HpPercent: 50, Revive: true),
        [30024] = new("特制核桃面包", Hp: 500),
        [30025] = new("橘子酱面包圈", Hp: 750),
        [30026] = new("特制培根面包卷", Hp: 1000),
        [30027] = new("三色干果面包", Hp: 1500),
        [30028] = new("蜂蜜牛奶面包", Hp: 2000),
        [30029] = new("黄金牛角面包", Hp: 2500),
        [30030] = new("贝奈特特制", Hp: 2000),
        [30031] = new("罐装果汁", Hp: 200),
        [30032] = new("罐装咖啡", Hp: 250),
        [30034] = new("樱花茶", HpPercent: 10),
        [30038] = new("樱花保养面膜", Ep: 150),
        [30039] = new("樱花虾炒饭", HpPercent: 20, Ep: 50),
    };

    public static Effect? Of(int itemId) => Effects.GetValueOrDefault(itemId);
}