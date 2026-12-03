using System;
using System.Text;

// V5: Neon Arcade. Top-level statements and reusable static methods.
// Optional difficulty modes extend the original five-question addition brief.
Console.OutputEncoding = Encoding.UTF8;
const int QuestionCount = 5;
Random random = new Random();

while (true)
{
    Screen("NEON ARCADE");
    Logo();
    Line("        ★  THE NUMBER ADVENTURE  ★", ConsoleColor.Yellow);
    Line("  [1] START QUEST     [2] HOW TO PLAY     [3] EXIT", ConsoleColor.Cyan);
    Console.Write("\n  Select an option > ");
    string? menu = Console.ReadLine();
    if (menu == null || menu == "3") break;
    if (menu == "2")
    {
        Screen("HOW TO PLAY");
        Line("  Answer five addition questions at your own pace.", ConsoleColor.White);
        Line("  Enter a whole number and press Enter.", ConsoleColor.White);
        Line("  Invalid input does not cost a question.", ConsoleColor.Yellow);
        Line("  Build a streak by answering correctly in a row!", ConsoleColor.Cyan);
        if (!Continue()) break;
        continue;
    }
    if (menu != "1") { Line("  Please choose 1, 2 or 3.", ConsoleColor.Yellow); if (!Continue()) break; continue; }

    Screen("CHOOSE YOUR QUEST");
    Line("  [1] EXPLORER   |  Numbers 1–5", ConsoleColor.Green);
    Line("  [2] ADVENTURER |  Numbers 1–10 (original quiz)", ConsoleColor.Cyan);
    Line("  [3] CHAMPION   |  Numbers 1–20", ConsoleColor.Magenta);
    int max;
    while (true)
    {
        Console.Write("  Difficulty > ");
        string? level = Console.ReadLine();
        if (level == null) return;
        if (level == "1") { max = 5; break; }
        if (level == "2") { max = 10; break; }
        if (level == "3") { max = 20; break; }
        Line("  Choose 1, 2 or 3.", ConsoleColor.Yellow);
    }

    int score = 0, streak = 0, bestStreak = 0;
    for (int i = 1; i <= QuestionCount; i++)
    {
        int first = random.Next(1, max + 1);
        int second = random.Next(1, max + 1);
        Screen($"QUEST {i:00} / {QuestionCount:00}");
        Line($"  SCORE {score:00}    STREAK {streak:00}    BEST {bestStreak:00}", ConsoleColor.Yellow);
        Bar("PROGRESS", i - 1, QuestionCount);
        Line("  ╔════════════════════════════════════════════╗", ConsoleColor.Magenta);
        Line("  ║              SOLVE THE PUZZLE              ║", ConsoleColor.Magenta);
        Line("  ║" + Center($"{first} + {second} = ?", 44) + "║", ConsoleColor.Cyan);
        Line("  ╚════════════════════════════════════════════╝", ConsoleColor.Magenta);
        int answer;
        while (true)
        {
            Console.Write("  YOUR ANSWER > ");
            string? input = Console.ReadLine();
            if (input == null) return;
            if (int.TryParse(input, out answer)) break;
            Line("  ! Try a whole number, such as 7.", ConsoleColor.Yellow);
        }
        if (answer == first + second)
        {
            score++;
            streak++;
            bestStreak = Math.Max(bestStreak, streak);
            Line("\n  [ +1 POINT ]  ★ GREAT WORK! ★", ConsoleColor.Green);
            if (streak == 3) Line("  ACHIEVEMENT UNLOCKED: THREE IN A ROW!", ConsoleColor.Magenta);
        }
        else
        {
            streak = 0;
            Line($"\n  GOOD TRY! The answer is {first + second}.", ConsoleColor.Yellow);
            Line("  Every question is a chance to learn.", ConsoleColor.White);
        }
        Bar("COMPLETED", i, QuestionCount);
        if (!Continue()) return;
    }

    Screen("QUEST COMPLETE");
    Line("          ___________", ConsoleColor.Yellow);
    Line("         '._==_==_=_.'", ConsoleColor.Yellow);
    Line("         .-\\:      /-.", ConsoleColor.Yellow);
    Line("        | (|:.     |) |", ConsoleColor.Yellow);
    Line("         '-|:.     |-'", ConsoleColor.Yellow);
    Line("           \\::.    /", ConsoleColor.Yellow);
    Line("            '::. .'", ConsoleColor.Yellow);
    Line("              ) (", ConsoleColor.Yellow);
    Line("            _.' '._", ConsoleColor.Yellow);
    Line("           '-------'", ConsoleColor.Yellow);
    Line($"  FINAL SCORE: {score} / {QuestionCount}    ACCURACY: {100 * score / QuestionCount}%", ConsoleColor.Cyan);
    Bar("ACCURACY", score, QuestionCount);
    Line("  STARS: " + new string('★', score) + new string('☆', QuestionCount - score), ConsoleColor.Yellow);
    Line($"  BEST STREAK: {bestStreak}", ConsoleColor.Magenta);
    Line(score == QuestionCount ? "  PERFECT QUEST! Amazing work!" : "  QUEST COMPLETE! Keep practising!", ConsoleColor.Green);
    if (!Continue()) break;
}
Console.ResetColor();
Console.WriteLine("Thanks for playing Maths Quest!");

// Presentation helpers keep display code separate from quiz logic.
static void Line(string text, ConsoleColor colour)
{
    Console.ForegroundColor = colour;
    Console.WriteLine(text);
    Console.ResetColor();
}
static void Screen(string title)
{
    if (!Console.IsOutputRedirected)
    {
        try { Console.Clear(); } catch (System.IO.IOException) { }
    }
    Line("  ╔════════════════════════════════════════════════════════════╗", ConsoleColor.DarkCyan);
    Line("  ║" + Center(title, 60) + "║", ConsoleColor.Cyan);
    Line("  ╚════════════════════════════════════════════════════════════╝", ConsoleColor.DarkCyan);
}
static string Center(string text, int width)
{
    int left = Math.Max(0, (width - text.Length) / 2);
    return text.PadLeft(text.Length + left).PadRight(width);
}
static void Bar(string label, int value, int total)
{
    int filled = 20 * value / total;
    Console.Write($"  {label,-10} [");
    Console.ForegroundColor = ConsoleColor.Green;
    Console.Write(new string('█', filled));
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.Write(new string('░', 20 - filled));
    Console.ResetColor();
    Console.WriteLine($"] {value}/{total}");
}
static bool Continue()
{
    Console.Write("\n  Press Enter to continue...");
    return Console.ReadLine() != null;
}
static void Logo()
{
    Line("  __  __    _  _____ _   _ ____  ", ConsoleColor.Cyan);
    Line(" |  \\/  |  / \\|_   _| | | / ___| ", ConsoleColor.Cyan);
    Line(" | |\\/| | / _ \\ | | | |_| \\___ \\ ", ConsoleColor.Blue);
    Line(" | |  | |/ ___ \\| | |  _  |___) |", ConsoleColor.Magenta);
    Line(" |_|  |_/_/   \\_\\_| |_| |_|____/ ", ConsoleColor.Magenta);
    Line("       ___  _   _ _____ ____ _____ ", ConsoleColor.Yellow);
    Line("      / _ \\| | | | ____/ ___|_   _|", ConsoleColor.Yellow);
    Line("     | | | | | | |  _| \\___ \\ | |  ", ConsoleColor.DarkYellow);
    Line("     | |_| | |_| | |___ ___) || |  ", ConsoleColor.Yellow);
    Line("      \\__\\_\\\\___/|_____|____/ |_|  ", ConsoleColor.Yellow);
}
