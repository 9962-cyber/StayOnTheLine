using StayOnTheLine.Models;

namespace StayOnTheLine.Systems
{
    public class LoadingManager
    {
        private readonly List<ILoadingStep> _steps = new();
        private readonly Random _random = new();
        private int _currentStepIndex = 0;
        private bool _isCompleted = false;

        public float OverallProgress { get; private set; }
        public string CurrentStatus { get; private set; } = string.Empty;
        public bool IsCompleted => _isCompleted;
        public IReadOnlyList<ILoadingStep> Steps => _steps.AsReadOnly();

        public event EventHandler<LoadingProgressEventArgs>? ProgressChanged;
        public event EventHandler? LoadingCompleted;

        public LoadingManager()
        {
            RegisterDefaultSteps();
            RecalculateProgress();
        }

        private void RegisterDefaultSteps()
        {
            _steps.Add(new FrequencyInitializationStep());
            _steps.Add(new TrunkLineConnectionStep());
            _steps.Add(new IncidentLogDatabaseStep());
            _steps.Add(new AudioChannelCalibrationStep());
            _steps.Add(new SupervisorMemoVerificationStep());
            _steps.Add(new SystemReadyStep());
        }

        public void Tick()
        {
            if (_isCompleted || _steps.Count == 0) return;

            if (_currentStepIndex < _steps.Count)
            {
                var activeStep = _steps[_currentStepIndex];

                float stepIncrement = (float)(_random.NextDouble() * 3.5 + 1.2);

                if (_currentStepIndex == 2 && activeStep.StepProgress is >= 40f and <= 55f)
                {
                    stepIncrement = (float)(_random.NextDouble() * 0.8 + 0.2);
                }

                activeStep.Advance(stepIncrement);

                if (activeStep.IsCompleted)
                {
                    _currentStepIndex++;
                }
            }

            RecalculateProgress();

            if (_currentStepIndex >= _steps.Count && OverallProgress >= 100f && !_isCompleted)
            {
                _isCompleted = true;
                LoadingCompleted?.Invoke(this, EventArgs.Empty);
            }
        }

        public void FastForward()
        {
            if (_isCompleted) return;

            foreach (var step in _steps)
            {
                step.Complete();
            }

            _currentStepIndex = _steps.Count;
            RecalculateProgress();

            if (!_isCompleted)
            {
                _isCompleted = true;
                LoadingCompleted?.Invoke(this, EventArgs.Empty);
            }
        }

        private void RecalculateProgress()
        {
            if (_steps.Count == 0)
            {
                OverallProgress = 100f;
                return;
            }

            float totalWeight = 0f;
            float completedWeight = 0f;

            foreach (var step in _steps)
            {
                totalWeight += step.DurationWeight;
                completedWeight += (step.StepProgress / 100f) * step.DurationWeight;
            }

            OverallProgress = totalWeight > 0f ? (completedWeight / totalWeight) * 100f : 100f;
            OverallProgress = Math.Clamp(OverallProgress, 0f, 100f);

            if (_currentStepIndex < _steps.Count)
            {
                CurrentStatus = _steps[_currentStepIndex].StatusMessage;
            }
            else
            {
                CurrentStatus = "SYSTEM ONLINE. ALL LINES ACTIVE.";
            }

            string activeName = _currentStepIndex < _steps.Count ? _steps[_currentStepIndex].StepName : "Complete";
            ProgressChanged?.Invoke(this, new LoadingProgressEventArgs(OverallProgress, CurrentStatus, activeName, _isCompleted));
        }

        public void Reset()
        {
            _currentStepIndex = 0;
            _isCompleted = false;
            foreach (var step in _steps)
            {
                step.Reset();
            }
            RecalculateProgress();
        }
    }
}
