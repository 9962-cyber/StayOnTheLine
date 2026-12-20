using System;
using StayOnTheLine.Models;

namespace StayOnTheLine.Systems
{
    public static class ShiftScenarioFactory
    {
        public static bool HasScenario(int shiftNumber) => shiftNumber is 1 or 2 or 3 or 4;

        public static IShiftScenario Create(int shiftNumber)
        {
            return shiftNumber switch
            {
                1 => new Shift1TutorialScenario(),
                2 => new Shift2Scenario(),
                3 => new Shift3Scenario(),
                4 => new Shift4Scenario(),
                _ => new Shift1TutorialScenario()
            };
        }
    }
}
