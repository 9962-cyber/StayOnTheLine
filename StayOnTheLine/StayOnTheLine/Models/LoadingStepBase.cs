namespace StayOnTheLine.Models
{
    /// <summary>
    /// OOP Principle: INHERITANCE
    /// Abstract base class providing common state and behavior for all loading steps.
    /// Derived classes inherit these members.
    /// </summary>
    public abstract class LoadingStepBase : ILoadingStep
    {
        private float _stepProgress;

        public string StepName { get; }
        public string StatusMessage { get; protected set; }
        public float DurationWeight { get; }

        public float StepProgress
        {
            get => _stepProgress;
            private set => _stepProgress = Math.Clamp(value, 0f, 100f);
        }

        public bool IsCompleted => StepProgress >= 100f;

        protected LoadingStepBase(string stepName, string statusMessage, float durationWeight = 1.0f)
        {
            StepName = stepName ?? throw new ArgumentNullException(nameof(stepName));
            StatusMessage = statusMessage ?? throw new ArgumentNullException(nameof(statusMessage));
            DurationWeight = Math.Max(0.1f, durationWeight);
            StepProgress = 0f;
        }

        public virtual void Advance(float amount)
        {
            if (IsCompleted) return;

            StepProgress += amount;
            if (IsCompleted)
            {
                OnStepCompleted();
            }
        }

        public virtual void Complete()
        {
            StepProgress = 100f;
            OnStepCompleted();
        }

        public virtual void Reset()
        {
            StepProgress = 0f;
        }

        protected virtual void OnStepCompleted()
        {
        }
    }
}
