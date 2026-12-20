using System;
using System.Collections.Generic;

namespace StayOnTheLine.Models.Dialogue
{
    public sealed record ConversationScript(IReadOnlyList<DialogueNode> Nodes, string StartNodeId)
    {
        public string CallLabel { get; init; } = string.Empty;

        public TimeSpan ClockStart { get; init; } = new(1, 50, 0);

        public string SeenFlag { get; init; } = string.Empty;

        public string EndTitle { get; init; } = "THREAD STILL OPEN";
        public string EndBody { get; init; } = string.Empty;
        public string EndButton { get; init; } = "RETURN TO QUEUE";

        public string? EndStatus { get; init; }

        public string? StartStatus { get; init; }

        public bool ShowContactPortrait { get; init; } = true;
    }
}
