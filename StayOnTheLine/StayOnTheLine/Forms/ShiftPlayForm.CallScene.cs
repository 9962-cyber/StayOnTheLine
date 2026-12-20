using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using StayOnTheLine.Controls;
using StayOnTheLine.Models;

namespace StayOnTheLine.Forms
{
    public partial class ShiftPlayForm
    {
        private const string CallerTag = "INCOMING / VOICE";
        private const string DeskTag = "AT YOUR DESK";

        private Image? _callerRoomBg;
        private Image? _deskBg;

        private PhoneCallScene? _callScene;
        private readonly Dictionary<string, Image?> _callSprites = new(StringComparer.OrdinalIgnoreCase);
        private static readonly Regex SpeakerLine = new(@"^([A-Z][A-Z0-9 .'\-]{1,30}):\s*(.+)$");

        private static bool IsPhoneSceneCall(EmergencyCall call) =>
            !call.IsRestricted && call.CallerName.StartsWith("CHLOE", StringComparison.OrdinalIgnoreCase);

        private bool ShouldRouteToCallScene()
        {
            var call = CurrentCall;
            if (!IsPhoneSceneCall(call)) return false;
            if (_callScene is { Active: true }) return true;
            return call.Stage != CallStage.Ringing && call.Stage != CallStage.Resolved;
        }

        private PhoneCallScene EnsureCallScene()
        {
            if (_callScene != null) return _callScene;
            _callerRoomBg = TryLoadImage("chloe_room_bg.png") ?? TryLoadImage("tutorialdialouge_bg.png") ?? _imgDeskRoom;
            _deskBg = TryLoadImage("dispatch_desk_bg.png") ?? _imgDeskRoom;
            _callScene = new PhoneCallScene { SceneBackground = _callerRoomBg };
            _callScene.ChoiceSelected += (s, index) =>
            {
                if (index >= 0 && index < _currentChoices.Count) _currentChoices[index].OnClick();
            };
            _callScene.Ended += (s, e) => ApplyResponsiveLayout();
            Controls.Add(_callScene);
            LayoutCallScene();
            Resize += (s, e) => LayoutCallScene();
            return _callScene;
        }

        private void LayoutCallScene()
        {
            if (_callScene == null) return;
            _callScene.Bounds = ClientRectangle;
            if (_callScene.Active) _callScene.BringToFront();
        }

        private void PlayInCallScene(string text)
        {
            var scene = EnsureCallScene();
            LayoutCallScene();

            _targetDialogue = _displayedDialogue = text;
            _typewriterCharIndex = text.Length;
            _lblCallTranscript.Text = text;

            scene.PlayLines(ToCallSceneLines(text));
            scene.BringToFront();
        }

        private void SyncCallSceneChoices()
        {
            if (_callScene is not { Active: true }) return;
            var call = CurrentCall;
            if (!IsPhoneSceneCall(call))
            {
                _callScene.Close();
                return;
            }
            if (call.Stage == CallStage.Resolved)
            {
                _callScene.EndAfterLines();
                return;
            }
            _callScene.SetChoices(_currentChoices
                .Select(c => (StripIcon(c.Caption), c.IsRecommended && Scenario.HasTutorialGuidance))
                .ToList());
        }

        private string CallerLabel => CurrentCall.IdentityVerified ? "CHLOE" : "CALLER";

        private static bool IsCallerSpeaker(string speaker) =>
            speaker.StartsWith("CHLOE", StringComparison.OrdinalIgnoreCase) ||
            speaker.StartsWith("CALLER", StringComparison.OrdinalIgnoreCase);

        private static readonly HashSet<string> DeskSpeakers = new(StringComparer.OrdinalIgnoreCase)
            { "YOU", "KRISHA", "CHARM", "CHARMEE", "YSA", "STEFF", "SYSTEM" };

        private static bool IsTerminalReadout(string line) =>
            line.Any(char.IsLetter) && !line.Any(char.IsLower);

        private IEnumerable<CallSceneLine> ToCallSceneLines(string text)
        {
            foreach (var raw in text.Replace("\r\n", "\n").Split('\n'))
            {
                string line = raw.Trim();
                if (line.Length == 0) continue;

                var m = SpeakerLine.Match(line);
                string label = m.Success ? m.Groups[1].Value.Trim() : string.Empty;
                bool knownSpeaker = m.Success && (IsCallerSpeaker(label) || DeskSpeakers.Contains(label) ||
                                                  label.Equals(Profile.OperatorName, StringComparison.OrdinalIgnoreCase));

                if (!knownSpeaker && !line.StartsWith("[") && IsTerminalReadout(line))
                {
                    yield return new CallSceneLine(string.Empty, line, null, "TERMINAL", ClearPortrait: true);
                    continue;
                }
                if (!knownSpeaker) m = Match.Empty;

                if (!m.Success)
                {
                    bool stage = line.StartsWith("[") || line.StartsWith("(");
                    string said0 = line.Trim('"', '“', '”');
                    yield return stage
                        ? new CallSceneLine(string.Empty, line, DeskPersonIn(line), string.Empty, DeskPersonIn(line) != null ? _deskBg : null)
                        : new CallSceneLine(CallerLabel, said0, ChloePortraitFor(said0), CallerTag, _callerRoomBg);
                    continue;
                }

                string speaker = m.Groups[1].Value.Trim();
                string said = m.Groups[2].Value.Trim().Trim('"');
                if (speaker == "SYSTEM")
                {
                    yield return new CallSceneLine(string.Empty, "SYSTEM: " + said, null, "TERMINAL", ClearPortrait: true);
                    continue;
                }

                bool caller = IsCallerSpeaker(speaker);
                var deskPortrait = caller ? null : DeskPortraitFor(speaker);
                yield return new CallSceneLine(
                    caller ? CallerLabel : speaker == "CHARMEE" ? "CHARM" : speaker,
                    said,
                    caller ? ChloePortraitFor(said) : deskPortrait,
                    caller ? CallerTag : deskPortrait != null ? DeskTag : string.Empty,
                    caller ? _callerRoomBg : deskPortrait != null ? _deskBg : null);
            }
        }

        private Image? ChloePortraitFor(string said)
        {
            string l = said.ToLowerInvariant();
            string mood =
                l.Contains("please") || l.Contains("help") || l.Contains("hear") || l.Contains("door") ||
                l.Contains("happening") || l.Contains("danger") || l.Contains("near") ? "distressed" :
                l.Contains("nobody") || l.Contains("never") || l.Contains("waiting") || l.Contains("disappeared") ||
                l.Contains("wasn't just me") || l.Contains("hang up") || l.Contains("everyone does") ? "sad" :
                "calm";

            string fallback = mood switch { "distressed" => "chloe_distressed", "sad" => "chloe_sad", _ => "chloe_eeriecalm" };
            return CallSprite($"chloe_phone_{mood}", fallback);
        }

        private Image? DeskPersonIn(string direction) =>
            direction.Contains("Charm", StringComparison.OrdinalIgnoreCase) ? DeskPortraitFor("CHARM") :
            direction.Contains("Krisha", StringComparison.OrdinalIgnoreCase) ? DeskPortraitFor("KRISHA") :
            direction.Contains("Ysa", StringComparison.OrdinalIgnoreCase) ? DeskPortraitFor("YSA") : null;

        private Image? DeskPortraitFor(string speaker) => speaker switch
        {
            "KRISHA" => CallSprite("krisha_talking", "krisha_serious"),
            "CHARM" or "CHARMEE" => CallSprite("charm_default", "charm_smile"),
            "YSA" => CallSprite("ysa_talking", "ysa_serious"),
            _ => null
        };

        private Image? CallSprite(string name, string fallback)
        {
            if (!_callSprites.TryGetValue(name, out var img))
            {
                img = TryLoadImage(name + ".png") ?? TryLoadImage(fallback + ".png");
                _callSprites[name] = img;
            }
            return img;
        }

        private static string StripIcon(string caption)
        {
            int i = 0;
            while (i < caption.Length && !char.IsLetterOrDigit(caption[i]) && caption[i] != '"' && caption[i] != '[') i++;
            return caption.Substring(i).Trim();
        }
    }
}
