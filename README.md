# Maths Quest – Console Design

Seven independent procedural C# console examples for Level 3 learners, designed for children aged 6–9.

Run from the repository root with .NET 10: `dotnet run --file V1/MathsQuest.cs`. Replace V1 with V2, V3, V4, V5, V6 or V7. Alternatively copy one file into a Visual Studio 2026 Console App as Program.cs.

| Version | Design |
|---|---|
| V1 | Basic text |
| V2 | ASCII separators |
| V3 | Unicode separators and colour |
| V4 | Retro arcade and progress |
| V5 | Neon Arcade, difficulty, streaks and replay |
| V6 | Lost Kingdom: large ASCII adventure scenes, map and gems |

Five addition questions, operands 1–10, integer validation, friendly feedback, no personal data storage. V5 adds optional replay. Unicode rendering depends on terminal/font. See [design and testing guide](docs/Design.md). No external libraries or custom classes. Worked teaching examples, not original student assessment evidence. Code not yet compiled or tested in Visual Studio.

## V6 – The Lost Kingdom

Run `dotnet run --file V6/MathsQuest.cs`. Maximise the terminal (at least 76 columns and around 30 rows recommended). Five themed scenes, coloured ASCII art, progress map, gems, streaks and replay. Adventurer difficulty retains the original 1–10 operands; other modes are optional extensions. Arrays and static methods organise the presentation without custom classes. V6 has not been compiled or runtime-tested.

## V7 – The Dragon Kingdom

Run `dotnet run --file V7/MathsQuest.cs`. Maximise terminal (at least 82 columns and 32 rows). A 76×16 character canvas, two-dimensional array, procedural shapes, colour mapping, optional short animations, five lands, session-only best score and question review. Animation can be disabled in the menu and is disabled for redirected input/output. All operands are 1–10; no timer or personal data. This version introduces rendering concepts without custom classes. Not yet compiled or runtime-tested.
