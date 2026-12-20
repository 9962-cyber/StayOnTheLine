namespace StayOnTheLine.Models.Dialogue
{
    public sealed record DialogueChoice(string Text, string TargetNodeId)
    {
        public ChatMessage? Reply { get; init; }

        public string? EvidenceFlag { get; init; }
    }

    public sealed record PlayerAction(string Title, string Description, string ButtonText, string TargetNodeId)
    {
        public string? EvidenceFlag { get; init; }

        public SceneCue Cue { get; init; } = SceneCue.None;
    }
}
