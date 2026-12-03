using System;
using System.Text;
using System.Threading;

Console.OutputEncoding = Encoding.UTF8;
const int Count = 5;
Random random = new Random();
bool motion = !Console.IsOutputRedirected && !Console.IsInputRedirected;
string[] lands = { "Emerald Forest", "Frozen Peaks", "Royal Citadel", "Dragon Valley", "Crystal Vault" };
string[] stories = { "Find the hidden emerald among the trees.", "Cross the snowy mountain pass.", "Open the ancient castle gate.", "Help the friendly dragon find its crystal.", "Unlock the royal treasure chest." };
int record = 0; // Session only; nothing is saved.
try
{
    while (true)
    {
        Header("MATHS QUEST : THE DRAGON KINGDOM");
        Landscape(2, 0);
        Write("  [1] PLAY    [2] INSTRUCTIONS    [3] ANIMATION: " + (motion ? "ON" : "OFF") + "    [4] EXIT", ConsoleColor.Yellow);
        Write($"  Session best: {record}/{Count}", ConsoleColor.Cyan);
        Console.Write("  Select > ");
        string? menu = Console.ReadLine();
        if (menu == null || menu == "4") break;
        if (menu == "3") { motion = !motion && !Console.IsOutputRedirected && !Console.IsInputRedirected; continue; }
        if (menu == "2")
        {
            Header("HOW TO PLAY");
            Console.WriteLine("  Five addition puzzles. Each correct answer earns a crystal.");
            Console.WriteLine("  No timer, no lost lives. Wrong answers show the correct answer.");
            Console.WriteLine("  Type a whole number; invalid input can be retried.");
            if (!Pause()) break;
            continue;
        }
        if (menu != "1") { Write("  Choose 1, 2, 3 or 4.", ConsoleColor.Yellow); if (!Pause()) break; continue; }

        int score = 0, streak = 0, best = 0;
        int[] left = new int[Count], right = new int[Count], answers = new int[Count];
        bool[] earned = new bool[Count];
        for (int i = 0; i < Count; i++)
        {
            left[i] = random.Next(1, 11);
            right[i] = random.Next(1, 11);
            // Short optional scene animation, never during answer input.
            if (motion)
                for (int frame = 0; frame < 3; frame++)
                {
                    Header($"CHAPTER {i + 1}: {lands[i]}");
                    Landscape(i, frame);
                    Thread.Sleep(150);
                }
            Header($"CHAPTER {i + 1}: {lands[i]}");
            Landscape(i, 0);
            Map(i, earned);
            Write($"  CRYSTALS {score}/{Count}     STREAK {streak}     BEST {best}", ConsoleColor.Yellow);
            Write("  " + stories[i], ConsoleColor.Cyan);
            Write("  +--------------------------------------------------------------------------+", ConsoleColor.DarkCyan);
            Write("  |" + Centre($"{left[i]} + {right[i]} = ?", 74) + "|", ConsoleColor.White);
            Write("  +--------------------------------------------------------------------------+", ConsoleColor.DarkCyan);
            while (true)
            {
                Console.Write("  Answer > ");
                string? input = Console.ReadLine();
                if (input == null) return;
                if (int.TryParse(input, out answers[i])) break;
                Write("  Please enter a whole number. Try again!", ConsoleColor.Yellow);
            }
            earned[i] = answers[i] == left[i] + right[i];
            if (earned[i])
            {
                score++; streak++; best = Math.Max(best, streak);
                Write("  <♦> CRYSTAL FOUND! Excellent work!", ConsoleColor.Green);
                if (streak == 3) Write("  *** ACHIEVEMENT: CRYSTAL COMBO ***", ConsoleColor.Magenta);
            }
            else
            {
                streak = 0;
                Write($"  Good try! The answer is {left[i] + right[i]}.", ConsoleColor.Yellow);
            }
            if (!Pause()) return;
        }
        record = Math.Max(record, score);
        Header("THE KINGDOM CELEBRATES YOUR ADVENTURE");
        Landscape(4, 0);
        Map(Count, earned);
        Write($"  SCORE {score}/{Count}  |  ACCURACY {score * 100 / Count}%  |  BEST STREAK {best}", ConsoleColor.Cyan);
        Write("  " + new string('★', score) + new string('☆', Count - score), ConsoleColor.Yellow);
        Write(score == Count ? "  LEGENDARY DRAGON HERO!" : "  WELL DONE, BRAVE EXPLORER!", ConsoleColor.Green);
        if (!Pause()) break;
        Header("YOUR QUEST REVIEW");
        for (int i = 0; i < Count; i++)
            Write($"  {i + 1}. {left[i]} + {right[i]} = {left[i] + right[i]}   Your answer: {answers[i]}   {(earned[i] ? "Correct" : "Keep practising")}", earned[i] ? ConsoleColor.Green : ConsoleColor.Yellow);
        if (!Pause()) break;
    }
}
finally { Console.ResetColor(); }

static void Header(string title)
{
    if (!Console.IsOutputRedirected)
        try { Console.Clear(); } catch (System.IO.IOException) { }
    Write("╔" + new string('═', 78) + "╗", ConsoleColor.DarkCyan);
    Write("║" + Centre(title, 78) + "║", ConsoleColor.Cyan);
    Write("╚" + new string('═', 78) + "╝", ConsoleColor.DarkCyan);
}
static string Centre(string s, int width) => s.PadLeft(s.Length + Math.Max(0, (width - s.Length) / 2)).PadRight(width);
static void Write(string s, ConsoleColor c)
{
    Console.ForegroundColor = c;
    Console.WriteLine(s);
    Console.ResetColor();
}
static bool Pause()
{
    Console.Write("  Press Enter to continue...");
    return Console.ReadLine() != null;
}
static void Map(int current, bool[] earned)
{
    Console.Write("  JOURNEY  ");
    for (int j = 0; j < earned.Length; j++)
    {
        Console.ForegroundColor = j == current ? ConsoleColor.Cyan : j < current && earned[j] ? ConsoleColor.Green : ConsoleColor.Gray;
        Console.Write(j == current ? "[YOU]" : j < current ? (earned[j] ? "[♦]" : "[✓]") : "[?]");
        Console.ResetColor();
        if (j < earned.Length - 1) Console.Write("────");
    }
    Console.WriteLine();
}

// A tiny character renderer: each symbol is a coloured pixel.
// A two-dimensional array holds the scene before it is drawn.
static void Landscape(int scene, int frame)
{
    const int W = 76, H = 16;
    char[,] pixels = new char[H, W];
    for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++) pixels[y,x] = y >= 13 ? 'g' : ' ';
    void Put(int x, int y, char c)
    {
        if (x >= 0 && x < W && y >= 0 && y < H) pixels[y,x] = c;
    }
    void Rect(int x, int y, int w, int h, char c)
    {
        for (int dy = 0; dy < h; dy++)
            for (int dx = 0; dx < w; dx++) Put(x+dx,y+dy,c);
    }
    void Triangle(int x, int y, int h, char c)
    {
        for (int dy = 0; dy < h; dy++)
            for (int dx = -dy; dx <= dy; dx++) Put(x+dx,y+dy,c);
    }
    for (int k = 0; k < 22; k++) Put((k*19+frame)%W, (k*7)%7, 's');
    Rect(63,1,5,2,'m');
    if (scene == 0)
    {
        for (int x = 6; x < W; x += 12)
        {
            Rect(x,10,2,4,'t');
            Triangle(x,3+(x%3),7,'f');
            Triangle(x,6,5,'f');
        }
        Rect(31,13,14,3,'p');
    }
    else if (scene == 1)
    {
        for (int x = 10; x < W; x += 17)
        {
            Triangle(x,2+x%3,11,'r');
            Triangle(x,2+x%3,4,'w');
        }
        Rect(0,14,W,2,'b');
    }
    else if (scene == 2)
    {
        Rect(14,6,48,7,'r');
        Rect(10,3,12,10,'w'); Rect(54,3,12,10,'w');
        for(int x=10;x<22;x+=4) Rect(x,2,2,2,'w');
        for(int x=54;x<66;x+=4) Rect(x,2,2,2,'w');
        Rect(34,9,8,4,'t'); Rect(15,6,2,2,'m'); Rect(59,6,2,2,'m');
        Rect(15,0,1,3,'w'); Rect(16,0,5,1,'d');
        Rect(59,0,1,3,'w'); Rect(60,0,5,1,'d');
    }
    else if (scene == 3)
    {
        Triangle(24,3+frame%2,8,'d'); Triangle(47,3+frame%2,8,'d');
        Rect(26,8,27,4,'f'); Rect(49,5,10,4,'f');
        Rect(55,6,2,1,'m'); Rect(57,8,5,1,'f');
        Rect(29,11,3,2,'f'); Rect(45,11,3,2,'f');
        for(int x=61;x<70;x++) Put(x,8+(x+frame)%2,'o');
        Rect(18,10,9,1,'f');
    }
    else
    {
        Rect(22,5,32,8,'t'); Rect(20,4,36,2,'m');
        Rect(22,9,32,1,'m'); Rect(36,8,4,3,'m');
        for(int k=0;k<9;k++) Put(24+k*3,3+(k+frame)%2,'m');
    }
    for (int y=0;y<H;y++)
    {
        Console.Write("  ");
        ConsoleColor previous = ConsoleColor.Black;
        for(int x=0;x<W;x++)
        {
            char p=pixels[y,x];
            ConsoleColor colour=p switch {
                'g'=>ConsoleColor.DarkGreen,'f'=>ConsoleColor.Green,'t'=>ConsoleColor.DarkYellow,
                'm'=>ConsoleColor.Yellow,'s'=>ConsoleColor.DarkGray,'r'=>ConsoleColor.DarkGray,
                'w'=>ConsoleColor.White,'b'=>ConsoleColor.Cyan,'d'=>ConsoleColor.Magenta,
                'o'=>ConsoleColor.Red,'p'=>ConsoleColor.Gray,_=>ConsoleColor.Black};
            if(x==0 || colour!=previous) Console.ForegroundColor=colour;
            previous=colour;
            Console.Write(p==' ' ? ' ' : p=='s' ? '·' : '█');
        }
        Console.ResetColor();
        Console.WriteLine();
    }
}
