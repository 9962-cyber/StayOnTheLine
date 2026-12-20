namespace StayOnTheLine.Models
{
    public interface ISaveService
    {
        bool HasAnySaves();

        int? GetFirstAvailableSlot();

        int? GetMostRecentSlot();

        OperatorProfile? GetProfile(int slotIndex);

        IReadOnlyDictionary<int, OperatorProfile?> GetAllSlots();

        OperatorProfile CreateNewProfile(string operatorName, int? preferredSlot = null);

        void SaveProfile(OperatorProfile profile);

        bool DeleteProfile(int slotIndex);
    }
}
