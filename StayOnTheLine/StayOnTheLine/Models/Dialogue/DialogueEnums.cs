using System;

namespace StayOnTheLine.Models.Dialogue
{
    public enum ChatSender
    {
        Stef,
        Player,
        System,
        Narration,
        Charm
    }

    public enum ChatChannel
    {
        Terminal,
        Room
    }

    [Flags]
    public enum SceneCue
    {
        None = 0,
        AuditNotification = 1,
        SignalGlitch = 2,
        CloseAuditLog = 4,
        CharmEnters = 8,
        CharmLeaves = 16,
        StefReturns = 32,
        ConnectionLost = 64,
        OpenAuditLog = 128
    }
}
