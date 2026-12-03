# Maths Quest — Developer PowerShell and .NET commands

A beginner-friendly reference for Level 3 programming students using Visual Studio 2026. You do not need to memorise every command. Start with running the quiz, then learn the others when needed.

## 1. Which terminal?

| Environment | Purpose |
|---|---|
| Windows PowerShell 5.1 | Windows administration and general commands |
| PowerShell 7 (pwsh.exe) | Modern cross-platform PowerShell |
| Developer PowerShell | PowerShell with Visual Studio compiler, SDK and MSBuild paths configured |
| VS Code terminal | A terminal interface that can host PowerShell, Bash and other shells |
| Debian WSL2 | Linux environment for Linux Python, Docker and IoT |
| Administrator PowerShell | Elevated Windows permissions; not necessary for normal C# work |

Developer PowerShell is not a new language and does not automatically grant administrator permissions. Standard PowerShell can also run dotnet when the SDK is installed and on PATH.

## 2. Open Developer PowerShell

In Visual Studio 2026 choose Tools > Command Line > Developer PowerShell. Alternatively search Windows Start for Developer PowerShell for VS 2026. In Windows Terminal it may appear as a profile.

The prompt shows the current folder. Do not copy the prompt or the welcome banner as commands. Paste one command at a time. If you see >> unexpectedly, press Ctrl+C to cancel the unfinished input.

## 3. Check your tools

```powershell
$PSVersionTable
Get-Command msbuild
Get-Command cl.exe -ErrorAction SilentlyContinue
$env:VSINSTALLDIR
$env:PATH -split ';'
dotnet --info
dotnet --list-sdks
dotnet --list-runtimes
```

The lecturer's demonstrated setup was Visual Studio Community 2026 18.9.2, MSBuild 18.9.1.0, .NET SDKs 8.0.424 and 10.0.400. Your versions may differ. The C++ compiler is only available if its workload is installed.

## 4. Open the actual Maths Quest repository

Download or clone this repository, then open its folder in the terminal. If Git is installed:

```powershell
git clone https://github.com/Willxxx7/Maths-Quest-Console-Design.git
cd Maths-Quest-Console-Design
Get-Location
Get-ChildItem
```

If already cloned, navigate to your existing folder instead. Do not clone repeatedly. The seven versions are independent file-based C# examples, not seven confirmed project files.

## 5. Run the examples with .NET 10

From the repository root:

```powershell
dotnet run --file V1/MathsQuest.cs
dotnet run --file V2/MathsQuest.cs
dotnet run --file V3/MathsQuest.cs
dotnet run --file V4/MathsQuest.cs
dotnet run --file V5/MathsQuest.cs
dotnet run --file V6/MathsQuest.cs
dotnet run --file V7/MathsQuest.cs
```

Run one at a time. V1 is basic text; V7 is the advanced Dragon Kingdom example. Maximise the terminal for V6/V7. The file-based examples require .NET 10; .NET 8 alone is not sufficient for this workflow. The repository's main README records that these examples have not yet been compiled or runtime-tested. Report any errors rather than assuming they are student mistakes.

## 6. Create your own project in Visual Studio

Choose Create a new project > Console App (C#), name it MathsQuizPractice, select an installed supported framework and create. Copy ONE example into Program.cs if instructed; do not combine all seven entry points. Use F5 for debugging or Ctrl+F5 to run without debugging.

Alternatively create a separate practice project from the terminal (not inside an existing project folder):

```powershell
dotnet new console -n MathsQuizPractice
cd MathsQuizPractice
dotnet build
dotnet run
```

Open the generated .csproj in Visual Studio if desired. Never overwrite assessment work with a worked example.

## 7. Three essential project commands

| Command | WHAT | HOW | WHY |
|---|---|---|---|
| dotnet build | Compile | Resolves dependencies and invokes build tools | Detect compile-time errors |
| dotnet run | Build if needed and execute | Launches the project application | Try the quiz and check behaviour |
| dotnet test | Execute automated tests | Uses configured test projects and test tooling | Check repeatable expected behaviour |

Run these in the directory containing the relevant project or solution, or specify its path. The repository's standalone examples use the file-based run commands above instead. dotnet test does not automatically invent tests; no test project is assumed here. A successful build is not proof of correct logic.

```mermaid
flowchart LR
 A[Write C#] --> B[Build]
 B --> C{Build successful?}
 C -->|No| D[Read errors and correct code]
 D --> A
 C -->|Yes| E[Run quiz]
 E --> F[Test normal and invalid input]
 F --> G[Evaluate and improve]
```

## 8. Full command reference

| Command | Purpose |
|---|---|
| Get-Location or pwd | Show current directory |
| Get-ChildItem or dir | List files |
| cd folder | Change directory |
| cd .. | Move up one directory |
| Clear-Host or cls | Clear terminal |
| Ctrl+C | Interrupt a running command |
| dotnet --help | General CLI help |
| dotnet build --help | Build command help |
| dotnet new list | List project templates |
| dotnet new console | Create console project in current directory; use an empty practice folder |
| dotnet new console -n MathsQuizPractice | Create named project |
| dotnet restore | Restore NuGet dependencies |
| dotnet build | Compile project |
| dotnet build -c Release | Build release configuration |
| dotnet run | Run project |
| dotnet run --no-build | Run existing build; may be stale |
| dotnet test | Run configured automated tests |
| dotnet clean | Clean build outputs |
| dotnet publish -c Release | Produce deployment output |
| dotnet --info | SDK/runtime/environment details |
| dotnet --list-sdks | Installed SDKs |
| dotnet --list-runtimes | Installed runtimes |
| msbuild | Build compatible project or solution |
| Get-Command msbuild | Locate MSBuild |
| Get-Command cl.exe | Locate optional C++ compiler |
| git status | Inspect working tree |
| git diff | Inspect unstaged changes |
| git log --oneline | View commit history |
| git pull | Fetch and integrate remote changes; check local work first |

For an existing local Visual Studio project, navigate to its actual folder. The lecturer used ConsoleApp-MathsQuiz under source/repos; that is a local example, not the GitHub repository name.

## 9. Optional desktop shortcut

First try Windows+R, enter shell:Programs (or shell:Common Programs), find the Visual Studio shortcut and use Send to > Desktop (create shortcut).

If unavailable, run each line separately in PowerShell:

```powershell
$vsPath = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -property installationPath
$vsPath
$devShell = Join-Path $vsPath "Common7\Tools\Launch-VsDevShell.ps1"
Test-Path $devShell
```

Continue only if the last command returns True. The following is ONE line:

```powershell
$s = (New-Object -ComObject WScript.Shell).CreateShortcut("$([Environment]::GetFolderPath('Desktop'))\Developer PowerShell VS 2026.lnk"); $s.TargetPath = "powershell.exe"; $s.Arguments = "-NoExit -ExecutionPolicy RemoteSigned -File `"$devShell`""; $s.WorkingDirectory = $env:USERPROFILE; $s.Save()
```

Double-click the shortcut and run Get-Command msbuild. The lecturer observed an initial script-path warning followed by successful automatic discovery of the latest Visual Studio installation. The exact cause was not established. Do not disable security policies to suppress it. This shortcut is optional and may be restricted on managed college PCs.

## 10. Troubleshooting

| Problem | Action |
|---|---|
| >> prompt | Ctrl+C; paste one command at a time |
| dotnet not recognised | Check SDK installation and PATH; reopen terminal |
| No project found | Check Get-Location and dir; use file-based command for repository examples |
| File-based run unsupported | Check .NET 10 SDK selection with dotnet --version |
| MSBuild not found | Open Developer PowerShell and check Visual Studio workloads |
| Multiple entry points | Use only one example per practice project |
| ASCII art wraps | Maximise terminal and check font/width |
| Build succeeds but answer wrong | Test logic, boundaries and invalid input |
| curl -k fails in Windows PowerShell 5.1 | curl is an alias for Invoke-WebRequest; use curl.exe for native curl |

## 11. Student activity

Run V1. Predict what happens for a valid integer, a wrong answer and non-numeric input. Record expected and actual results. Run V7 and compare the interface, validation, usability and maintainability. Create your own design and explain your decisions using WHAT, HOW, WHY, IMPACT and JUDGEMENT. These examples are teaching resources, not original assessment evidence.

## 12. Progression towards industry

Begin with Visual Studio and C#, then CLI and testing, Git/GitHub, GitHub Actions CI/CD, Docker and WSL2, and eventually Portainer, MQTT and edge computing. AI agents, MCP (Model Context Protocol), ML and MPC (Model Predictive Control) are specialist extensions, not prerequisites for a maths quiz.

The goal is understanding, not command memorisation. Use this guide as a reference.

Further reading: [main repository guide](README.md), [design and testing](docs/Design.md), [Microsoft .NET CLI documentation](https://learn.microsoft.com/dotnet/core/tools/), [Visual Studio developer shells](https://learn.microsoft.com/visualstudio/ide/reference/command-prompt-powershell).
