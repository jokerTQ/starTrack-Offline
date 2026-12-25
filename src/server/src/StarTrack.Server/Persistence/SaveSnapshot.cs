using StarTrack.Server.Game;

namespace StarTrack.Server.Persistence;

/// <summary>One row of the mark list, with just enough of the payload to recognise the moment.</summary>
/// <remarks>
/// <see cref="Readable"/> is false when the payload was written in another
/// <see cref="ProgressRepository"/> snapshot format or cannot be parsed. Such a mark stays visible
/// (so the operator knows it exists) but the page refuses to roll back to it.
/// </remarks>
public sealed record SaveSnapshotRow(
    long Id,
    string Label,
    long CreatedAt,
    int PlayerLevel,
    int QuestCount,
    int RoleCount,
    bool Readable);

/// <summary>
/// A loaded mark. <see cref="Found"/> separates "this id is not yours" from "this payload is from
/// an older format", which the endpoint answers with 404 and 409 respectively.
/// </summary>
public sealed record SaveSnapshotDetail(
    bool Found,
    bool Readable,
    PlayerProgressSnapshot? Snapshot);
