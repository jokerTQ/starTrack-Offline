using System.Security.Cryptography;
using System.Text;

namespace StarTrack.Server.Pandora;

/// <summary>One file of the tree, addressed the way the client concatenates it.</summary>
public sealed record PandoraDocument(string Path, string Body, string ContentType);

/// <summary>
/// The Pandora operational tree -- the static HTTP content behind the 地域活动 panel.
///
/// PandoraManager has no RPC and no manifest: <c>GetPandoraData</c> runs four download steps
/// (<c>PandoraManager.cs:267-281</c>) and each one is two bare GETs, a version text file and then the
/// JSON it describes (<c>:445-546</c>), addressed as <c>{PandoraPath}{dir}/pandora_{dir}{0}{_version.txt|.json}</c>
/// with <c>{0}</c> filled by <c>VER_KEYWORD_DEFINE[(int)BR.Edition]</c> -- <c>_CNAN</c>, the same
/// suffix every exported design table carries (<c>:262-265,87-94</c>, <c>PandoraDefine.cs:41-55</c>).
/// Artwork is a third GET under <c>pic/</c> (<c>:849-853</c>), so hosting none is only correct while no
/// row names one.
///
/// Two of these files are load-bearing for the shape of the answer, and both are the reason this is
/// generated rather than a directory of files on disk: the client reads the JSON with
/// <c>File.ReadAllLines(path)[0]</c> (<c>:621-637</c>), so a body with a newline in it parses as an
/// empty document, and it refuses an empty version text outright (<c>:470</c>, "pandora version is
/// empty"), which costs 20 retries before falling back to a local cache that does not exist. The
/// version string is therefore the digest of the body it describes: editing a row re-points the
/// client's cached copy on the next open, and no two files here can disagree.
///
/// Every page is an empty list, and that is all the evidence supports. The original CDN is dead and the
/// shipped APK carries no Pandora content, and the one row this tree used to serve -- 「限时领取行动力
/// 每日12:00–14:00、每日18:00–20:00」 with a 领取 button, read off CN03 f_0161 -- is not a
/// <c>pandora_action</c> row. The same block, word for word and without its button, is in CN08 f_0038:
/// that is <c>UIApRecharge.UpdateReceiveButton</c> polling <c>LimitedRewardUtil.IsRewardReceiveable</c>
/// (<c>UIApRecharge.cs:58-81</c>), a widget docked in the quick bar, and an action row has no time gate
/// at all -- its button lights on <c>link != 0</c> and is labelled by <c>link_text</c>
/// (<c>PanelPandora.cs:240-244</c>). The popup in those frames is <c>PanelQuickBar</c>, not
/// <c>panel_pandora</c>: its four ▶ buttons are <c>_btnNotifier/_btnIdentify/_btnLoginBonus/_btnRanking</c>
/// (<c>PanelQuickBar.cs:81-93</c>) where the Pandora panel's four are page tabs
/// (<c>PanelPandora.cs:31-40</c>).
///
/// Hosting the tree is still not optional: <c>PandoraManager.Awake</c> runs <c>GetPandoraData</c>
/// (<c>:202-205</c>), so the eight GETs fire when the city map loads whether anyone opens the panel or
/// not, and an empty page is also what the panel does with nothing to show -- it lights
/// <c>_pandoraErrorTip</c> (<c>PanelPandora.cs:230-235</c>).
/// </summary>
public static class PandoraTree
{
    /// <summary>URL prefix handed to the client as <c>PatchServerInfo.PandoraPath</c>. No trailing slash.</summary>
    public const string RequestPath = "/pandora";

    /// <summary><c>VER_KEYWORD_DEFINE[(int)BR.Edition]</c> for the CN Android build.</summary>
    public const string EditionSuffix = "_CNAN";

    /// <summary>
    /// The one body this server has a source for. <c>rows</c> reaches the client through
    /// <c>LuaTableConverter</c>, which accepts an array and keys it from 1
    /// (<c>Game.Core.Common.Json/LuaTableConverter.cs:96-108</c>), and it stays on a single line because
    /// the readers only ever look at the first one.
    /// </summary>
    public const string EmptyPage = """{"rows":[]}""";

    /// <summary>The eight files of the four download steps, keyed by their path under <see cref="RequestPath"/>.</summary>
    public static IReadOnlyList<PandoraDocument> Documents { get; } = Build();

    public static PandoraDocument? Find(string relativePath) =>
        Documents.FirstOrDefault(doc => doc.Path == relativePath);

    private static IReadOnlyList<PandoraDocument> Build()
    {
        // The gift page reads the mall's own page 2 and never this file (PandoraManager.cs:665-669); the
        // incentive page would parse yyyyMMddHHmm windows nobody in the package can date (:671-700).
        var paths = new[]
        {
            $"board/pandora_board{EditionSuffix}.json",
            $"action/pandora_action{EditionSuffix}.json",
            $"gift_package/pandora_gift_package{EditionSuffix}.json",
            $"incentive/incentive_table{EditionSuffix}.json",
        };
        var data = paths.Select(path => new PandoraDocument(path, EmptyPage, "application/json")).ToList();
        return data
            .Concat(data.Select(document => new PandoraDocument(
                VersionPath(document.Path), Digest(document.Body), "text/plain")))
            .ToList();
    }

    private static string VersionPath(string dataPath) =>
        dataPath[..dataPath.IndexOf('.')] + "_version.txt";

    private static string Digest(string body) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(body)))[..16];
}
