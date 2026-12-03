# Design and testing guide

## Brief
Offline, untimed five-question addition quiz for ages 6–9. Operands 1–10, friendly feedback, final score, no persistent personal data.

## Wireframe
```text
+----------------------------+
|        MATHS QUEST         |
| Question 2/5   Score: 1    |
|       4 + 3 = ?            |
| Your answer: ___           |
| Feedback: Great work!      |
+----------------------------+
```
Compare plain text, ASCII separators, Unicode and colour. Do not rely on colour alone. V5 adds optional menu and replay.

## Pseudocode
SET score TO 0; REPEAT five times: generate operands, display question, retry input until valid integer, compare answer, increment score if correct, display feedback. Finally display score.

```mermaid
flowchart TD
 A[Initialise score] --> B[Generate question]
 B --> C[Read input]
 C --> D{Valid integer?}
 D -->|No| C
 D -->|Yes| E{Correct?}
 E -->|Yes| F[Increment score]
 E -->|No| G[Show correct answer]
 F --> H{Five completed?}
 G --> H
 H -->|No| B
 H -->|Yes| I[Show final score]
```
EOF exits in the implementation.

## Data dictionary
| Identifier | Type | Category | Range / purpose |
|---|---|---|---|
| QuestionCount | int | constant | 5 |
| random | Random | local | generator |
| score | int | local | 0–5 |
| i | int | loop local | 1–5 in loop |
| first, second | int | local | 1–10 |
| input | string? | local | raw input or null |
| answer | int | local | any valid Int32 |
| correct | bool | local | comparison result |
| choice (V5) | string? | local | menu input |

## Test plan
Temporarily fix operands to 4 and 3 for reproducible tests, then restore random generation.
| Test | Expected |
|---|---|
| 7 | correct, score increases |
| 8 | wrong, score unchanged |
| abc, blank, 2.5 | retry same question |
| 2147483648 | retry |
| operands 1 and 10 | valid extremes |
| all correct / all wrong | score 5 / 0 |
| EOF | graceful exit |
| V5 invalid menu option | retry menu |

## Build and challenges
Start with fixed operands, add selection, validation, random numbers, loop and score. Then add colours and progress. Debug at the comparison using Autos, Locals and Watch. Save and rebuild if source differs; hover over unbound breakpoints for the warning.
Try subtraction, difficulty selection or extracting a reusable static method. Generate a data dictionary using Copilot and verify against code. Record design, code, tests and refinements. No OOP required.
