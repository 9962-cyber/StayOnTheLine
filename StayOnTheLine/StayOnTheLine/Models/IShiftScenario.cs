using System.Collections.Generic;

namespace StayOnTheLine.Models
{
    public interface IShiftScenario
    {
        int ShiftNumber { get; }
        string ShiftTitle { get; }
        string SupervisorName { get; }
        int InitialUnits { get; }
        bool HasTutorialGuidance { get; }

        ShiftBriefing Briefing { get; }
        List<EmergencyCall> GenerateCalls();
        string GetDebriefMessage(ShiftState state);
    }
}
