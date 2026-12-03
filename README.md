# Maths Quest – Console Design

Five procedural C# console examples for learners aged 6–9 (the intended quiz audience). Teaching resource for Level 3 programming.

## Run with .NET 10

Clone or download this repository. Open Developer PowerShell in its root and run `dotnet run --file V1/MathsQuest.cs`. Replace V1 with V2, V3, V4 or V5 to try another design. Each file is independent; do not combine their top-level statements into one project. Alternatively, create a Console App in Visual Studio 2026 and replace Program.cs with one example.

| Version | Interface |
|---|---|
| V1 | Basic text |
| V2 | ASCII borders |
| V3 | Unicode borders and colour |
| V4 | Retro arcade |
| V5 | Menu, progress and results |

All versions ask five addition questions using operands 1–10, accept whole-number answers, retry invalid input and give encouraging feedback. No personal data is stored. V5 adds optional replay/menu navigation. Use a Unicode-capable terminal for V3–V5. No external packages or custom classes are required.

See [design and testing guide](docs/Design.md) for wireframes, pseudocode, data dictionary, tests and challenges. These are worked teaching examples, not original student assessment evidence.
