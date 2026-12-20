namespace StayOnTheLine.Models
{
    public enum DispatchActionType
    {
        Ask,
        Log,
        Trace,
        Send,
        Hold,
        Flag
    }

    public enum CallQueueStatus
    {
        Live,
        Waiting,
        OnHold,
        Resolved,
        Restricted
    }

    public enum CallStage
    {
        Ringing,
        Inquiry,
        LogInspection,
        DiscrepancyChoice,
        Resolution,
        Resolved
    }
}
