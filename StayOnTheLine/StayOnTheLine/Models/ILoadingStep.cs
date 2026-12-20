namespace StayOnTheLine.Models
{
    public interface ILoadingStep
    {
        string StepName { get; }

        string StatusMessage { get; }

        float DurationWeight { get; }

        float StepProgress { get; }

        bool IsCompleted { get; }

        void Advance(float amount);

        void Complete();

        void Reset();
    }
}
