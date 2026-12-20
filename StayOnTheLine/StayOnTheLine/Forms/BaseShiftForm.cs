using System;
using System.Drawing;
using System.Windows.Forms;
using StayOnTheLine.Models;
using StayOnTheLine.Systems;

namespace StayOnTheLine.Forms
{
    /// <summary>
    /// OOP Principle: INHERITANCE
    /// Inherits from BaseGameForm, standardizing borderless fullscreen,
    /// double buffering, and black background across all dispatch gameplay shifts.
    /// </summary>
    public abstract class BaseShiftForm : BaseGameForm
    {
        public OperatorProfile Profile { get; }
        public IShiftScenario Scenario { get; }
        public ShiftState State { get; }

        protected BaseShiftForm(OperatorProfile profile, IShiftScenario scenario)
        {
            Profile = profile ?? new OperatorProfile(1, "OPERATOR");
            Scenario = scenario ?? throw new ArgumentNullException(nameof(scenario));
            State = new ShiftState(scenario.InitialUnits);

            InitializeBaseShift();
        }

        private void InitializeBaseShift()
        {
            KeyDown += BaseShiftForm_KeyDown;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AudioManager.Instance.StopMenuAmbience();
            OnShiftStarted();
        }

        private void BaseShiftForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                OpenInGameSettings();
            }
        }

        protected void OpenInGameSettings()
        {
            using var settings = new SettingsForm
            {
                CurrentProfile = Profile,
                ShowExitButton = true
            };

            var result = settings.ShowDialog(this);
            if (result == DialogResult.Abort)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
            else
            {
                OnSettingsUpdated();
            }
        }

        protected virtual void OnSettingsUpdated() { }

        protected virtual void OnShiftStarted() { }
        protected virtual void OnCallSelected(EmergencyCall call) { }
        protected virtual void OnActionExecuted(DispatchActionType action, EmergencyCall call) { }
        protected virtual void OnShiftCompleted() { }
    }
}
