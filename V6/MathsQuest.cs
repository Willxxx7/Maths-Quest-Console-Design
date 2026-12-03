using System;
using System.Text;
Console.OutputEncoding = Encoding.UTF8;
const int Count = 5;
Random rng = new Random();
string[] places = { "THE FOREST", "THE MOUNTAINS", "THE CASTLE", "THE DRAGON CAVE", "THE TREASURE VAULT" };
string[] scenes = {
"""
                 /\                 /\                /\
                /**\               /**\              /**\
               /****\             /****\            /****\
              /******\    /\     /******\          /******\
             /********\  /**\   /********\        /********\
                 ||     /****\      ||                ||
         ________||_______||________||________________||____
                  . . . . . . . . . . . . . .
                       THE ENCHANTED FOREST
""",
"""
                      /\              /\
                     /  \    /\      /  \
                    / /\ \  /  \    / /\ \
                   / /  \ \/ /\ \  / /  \ \
                  /_/    \__/  \_\/_/    \_\
             ____/                          \____
                   ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~
                        THE MOUNTAIN PASS
""",
"""
                   |>>>                    |>>>
                   |                       |
               _  _|_  _               _  _|_  _
              |;|_|;|_|;|             |;|_|;|_|;|
              \\.    .  /             \\.    .  /
               |  []   |     _   _     |   []  |
               |       |____| |_| |____|       |
               |  []        __ __         []   |
               |           /  |  \             |
             __|__________|___|___|____________|__
                         THE NUMBER CASTLE
""",
"""
                       /\                     /\
                  ____/  \___________________/  \____
                 /                                    \
                /       /\_/\                          \
               |       ( o.o )       ~ ~ ~              |
               |        > ^ <      ~       ~            |
               |       /|   |\    ~   FIRE  ~           |
               |      /_|___|_\    ~       ~            |
                \______________________________________/
                          THE DRAGON CAVE
""",
"""
                      ______________________
                     /_____________________/|
                    /_____________________/ |
                    |   *   *   *   *    |  |
                    |      _______       |  |
                    |     |   O   |      |  /
                    |_____|_______|______| /
                    |____________________|/
                       THE TREASURE VAULT
"""
};
ConsoleColor[] colours = { ConsoleColor.Green, ConsoleColor.Cyan, ConsoleColor.Magenta, ConsoleColor.Red, ConsoleColor.Yellow };
while (true)
{
    Screen("MATHS QUEST  /  THE LOST KINGDOM");
    Paint("""
             __  __    _  _____ _   _ ____
            |  \/  |  / \|_   _| | | / ___|
            | |\/| | / _ \ | | | |_| \___ \
            | |  | |/ ___ \| | |  _  |___) |
            |_|  |_/_/   \_\_| |_| |_|____/
                    Q U E S T
""", ConsoleColor.Cyan);
    Paint(scenes[2], ConsoleColor.Magenta);
    Paint("       [1] BEGIN ADVENTURE   [2] INSTRUCTIONS   [3] EXIT", ConsoleColor.Yellow);
    Console.Write("  Choose > ");
    string? menu = Console.ReadLine();
    if (menu == null || menu == "3") break;
    if (menu == "2")
    {
        Screen("YOUR MISSION");
        Paint("Travel through five lands by answering addition questions.", ConsoleColor.Cyan);
        Console.WriteLine("Every answer moves you forward. Correct answers earn gems.");
        Console.WriteLine("There is no timer. Invalid input can be retried.");
        if (!Pause()) break;
        continue;
    }
    if (menu != "1") { Paint("Choose 1, 2 or 3.", ConsoleColor.Yellow); if (!Pause()) break; continue; }
    Screen("SELECT DIFFICULTY");
    Console.WriteLine("  1. Explorer (1–5)    2. Adventurer (1–10)    3. Champion (1–20)");
    int max;
    while (true)
    {
        Console.Write("  Choose > ");
        string? level = Console.ReadLine();
        if (level == null) return;
        if (level == "1") { max = 5; break; }
        if (level == "2") { max = 10; break; }
        if (level == "3") { max = 20; break; }
        Paint("Please choose 1, 2 or 3.", ConsoleColor.Yellow);
    }
    int score = 0, streak = 0, best = 0;
    bool[] gems = new bool[Count];
    for (int i = 0; i < Count; i++)
    {
        int a = rng.Next(1, max + 1), b = rng.Next(1, max + 1);
        Screen($"CHAPTER {i + 1} / {Count}   |   {places[i]}");
        Map(i, gems);
        Paint(scenes[i], colours[i]);
        Paint($"  GEMS: {score}/{Count}     STREAK: {streak}     BEST: {best}", ConsoleColor.Yellow);
        Paint("  +------------------------------------------------------------+", ConsoleColor.Cyan);
        Paint("  |" + Centre($"UNLOCK THE PATH:  {a} + {b} = ?", 60) + "|", ConsoleColor.White);
        Paint("  +------------------------------------------------------------+", ConsoleColor.Cyan);
        int answer;
        while (true)
        {
            Console.Write("  Your answer > ");
            string? input = Console.ReadLine();
            if (input == null) return;
            if (int.TryParse(input, out answer)) break;
            Paint("  Try a whole number, such as 7. No gem lost.", ConsoleColor.Yellow);
        }
        gems[i] = answer == a + b;
        if (gems[i])
        {
            score++; streak++; best = Math.Max(best, streak);
            Paint("  <♦> GEM FOUND! Great work, adventurer!", ConsoleColor.Green);
            if (streak == 3) Paint("  *** ACHIEVEMENT: THREE IN A ROW! ***", ConsoleColor.Magenta);
        }
        else
        {
            streak = 0;
            Paint($"  Good try! The answer is {a + b}. Your adventure continues.", ConsoleColor.Yellow);
        }
        if (!Pause()) return;
    }
    Screen("ADVENTURE COMPLETE");
    Paint(scenes[4], ConsoleColor.Yellow);
    Map(Count, gems);
    Paint($"  GEMS COLLECTED: {score}/{Count}   ACCURACY: {100 * score / Count}%   BEST STREAK: {best}", ConsoleColor.Cyan);
    Paint("  [" + new string('█', score * 4) + new string('░', (Count - score) * 4) + "]", ConsoleColor.Green);
    Paint(score == Count ? "  LEGENDARY EXPLORER! All gems collected!" : "  WELL DONE! Every adventure helps you learn.", ConsoleColor.Yellow);
    if (!Pause()) break;
}
Console.ResetColor();
Console.WriteLine("Thanks for exploring!");
static void Paint(string text, ConsoleColor colour)
{
    Console.ForegroundColor = colour;
    Console.WriteLine(text);
    Console.ResetColor();
}
static string Centre(string text, int width) => text.PadLeft(text.Length + Math.Max(0, (width - text.Length) / 2)).PadRight(width);
static void Screen(string title)
{
    if (!Console.IsOutputRedirected)
        try { Console.Clear(); } catch (System.IO.IOException) { }
    Paint("╔" + new string('═', 72) + "╗", ConsoleColor.DarkCyan);
    Paint("║" + Centre(title, 72) + "║", ConsoleColor.Cyan);
    Paint("╚" + new string('═', 72) + "╝", ConsoleColor.DarkCyan);
}
static void Map(int current, bool[] gems)
{
    Console.Write("  MAP: ");
    for (int j = 0; j < gems.Length; j++)
    {
        Console.ForegroundColor = j == current ? ConsoleColor.Cyan : j < current && gems[j] ? ConsoleColor.Green : ConsoleColor.Gray;
        Console.Write(j == current ? "[YOU]" : j < current ? (gems[j] ? "[♦]" : "[✓]") : "[?]");
        Console.ResetColor();
        if (j < gems.Length - 1) Console.Write("──");
    }
    Console.WriteLine();
}
static bool Pause()
{
    Console.Write("\n  Press Enter to continue...");
    return Console.ReadLine() != null;
}
