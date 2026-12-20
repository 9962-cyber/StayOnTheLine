# Stay On The Line

A shift-based psychological horror emergency dispatcher game built in **C# / .NET 9 Windows Forms**, set at **Night Watch Emergency Services** (Object-Oriented Programming project).

---

## Overview

You are a night-shift emergency operator at **Night Watch Emergency Services** (23:00 – 03:00). Manage incoming 999 calls across a dual-view workstation, verify caller locations, monitor caller panic and trust, dispatch limited response units, document discrepancies, and uncover what is happening inside the records system.

---

## Key Features

- **Tutorial & 4 Playable Shifts**
  - **Tutorial & Operator Verification** — Onboarding, CRT verification overlay, and initial shift orientation.
  - **Shift 01 — Training Protocol** *(Supervisor: Krisha)* — Learn the dispatch desk, call queue, unit allocation, and incident logs.
  - **Shift 02 — Escalation** *(Supervisor: Ysa)* — Prioritize incoming calls, verify addresses, and document record discrepancies.
  - **Shift 03 — Records** *(Supervisor: Ysa)* — Investigate irregular login activity with an integrated Records Messenger and Audit Log.
  - **Shift 04 — Procedure** *(Supervisor: Ysa)* — Navigate strict procedural directives while uncovering audit log anomalies.
- **Dual-View Workstation**
  - Switch between the **Dispatch Desk** and the **CRT Computer Terminal**.
  - Manage the incoming call queue, real-time **Trust** and **Panic** meters, unit dispatch, address verification, incident logs, and discrepancy tracking.
- **Narrative & Presentation**
  - Pre-shift **Shift Briefing Book** and **Directive Binder / Evidence Dossier**.
  - Character dialogue scenes, phone-call scenes, and end-of-shift evaluation clipboard.
  - Retro CRT scanline styling, custom `IM FELL DW Pica SC` typography, and layered menu/shift audio with SFX.
- **Operator Archive & Settings**
  - Multiple operator save profiles, shift progression tracking, and persistent audio/display settings.

---

## OOP Principles & Architecture

- **Abstraction** — Interfaces decouple UI, scenarios, persistence, and loading steps (`IShiftScenario`, `ISaveService`, `ILoadingStep`).
- **Inheritance** — Shared form and loading behavior via base classes (`BaseGameForm` → `BaseShiftForm` → `ShiftPlayForm`; `LoadingStepBase` → concrete loading steps).
- **Polymorphism** — Shift scenarios (`Shift1TutorialScenario`, `Shift2Scenario`, `Shift3Scenario`, `Shift4Scenario`) and overridden shift lifecycle hooks drive each night's behavior uniformly.
- **Encapsulation** — Dedicated systems manage audio, saves, settings, dialogue state, and loading (`AudioManager`, `SaveManager`, `SettingsManager`, `DialogueRunner`, `LoadingManager`).

---

## Project Structure

```text
StayOnTheLine/
├── README.md
└── StayOnTheLine/
    ├── StayOnTheLine.slnx
    └── StayOnTheLine/
        ├── StayOnTheLine.csproj
        ├── Program.cs
        ├── Tutorial.cs
        ├── Dialoguepanel.cs
        ├── Assets/                 # Sprites, backgrounds, audio, and fonts
        ├── Controls/               # Custom WinForms controls & Messenger UI
        ├── Forms/                  # Main menu, archive, settings, briefings, and shift forms
        ├── Models/                 # Call, briefing, profile, settings, and dialogue models
        └── Systems/                # Audio, save, settings, scaling, dialogue, and shift scenarios
```

---

## Prerequisites & How to Run

- **OS:** Windows
- **SDK:** [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) (`net9.0-windows7.0`)

### Run via CLI

```bash
git clone https://github.com/9962-cyber/StayOnTheLine.git
cd StayOnTheLine
dotnet build StayOnTheLine/StayOnTheLine/StayOnTheLine.csproj
dotnet run --project StayOnTheLine/StayOnTheLine/StayOnTheLine.csproj
```

### Run via Visual Studio

Open `StayOnTheLine/StayOnTheLine.slnx` in Visual Studio and press **F5** (or **Ctrl+F5**) to build and run.

---

## Controls

- **Mouse Click / `Enter` / `Space`** — Advance or fast-forward dialogue
- **`ESC`** — Open the pause menu
