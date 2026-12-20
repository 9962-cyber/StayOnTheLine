using System;

namespace StayOnTheLine.Models.Dialogue
{
    public sealed record ChatMessage(ChatSender Sender, string Text)
    {
        public ChatChannel Channel { get; init; } = ChatChannel.Terminal;

        public string? Portrait { get; init; }

        public SceneCue Cue { get; init; } = SceneCue.None;

        public bool IsAlert { get; init; }

        public int TimestampSkewMinutes { get; init; }

        public DateTime? Timestamp { get; init; }

        public bool IsIncoming => Sender is ChatSender.Stef or ChatSender.Charm;

        public string SpeakerName => Sender switch
        {
            ChatSender.Stef => "STEFF",
            ChatSender.Player => "YOU",
            ChatSender.Charm => "CHARM",
            ChatSender.System => "SYSTEM",
            _ => string.Empty
        };
    }
}
