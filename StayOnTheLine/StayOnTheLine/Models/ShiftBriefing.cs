using System.Collections.Generic;

namespace StayOnTheLine.Models
{
    public sealed record BriefingSceneLine(string Speaker, string Text, string? Sprite = null, string Tag = "");

    public sealed record ShiftBriefing(
        string ShiftLabel,
        string Hours,
        IReadOnlyList<string> Procedure,
        string Note)
    {
        public IReadOnlyList<BriefingSceneLine> OpeningScene { get; init; } = new List<BriefingSceneLine>();
    }
}
