using System;
// Independent .NET 10 console example, version 5.
const int QuestionCount = 5;
Random random = new Random();
while (true)
{
    Console.WriteLine("1. Start quiz   2. Exit");
    string? choice = Console.ReadLine();
    if (choice == null || choice == "2") break;
    if (choice != "1") { Console.WriteLine("Choose 1 or 2."); continue; }
int score = 0;
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("════════════════════════════════════════════════");
Console.WriteLine("* * * MATHS QUEST ARCADE * * *");
Console.WriteLine("════════════════════════════════════════════════");
Console.ResetColor();
Console.WriteLine("Answer five addition questions. Take your time!");
for (int i = 1; i <= QuestionCount; i++)
{
    int first = random.Next(1, 11);
    int second = random.Next(1, 11);
    Console.WriteLine($"\nQuestion {i} of {QuestionCount} | Score: {score}");
    Console.WriteLine("Progress: [" + new string('#', i - 1) + new string('-', QuestionCount - i + 1) + "]");
    Console.WriteLine("════════════════════════════════════════════════");
    Console.Write($"{first} + {second} = ");
    int answer;
    while (true)
    {
        string? input = Console.ReadLine();
        if (input == null) return;
        if (int.TryParse(input, out answer)) break;
        Console.Write("Please enter a whole number: ");
    }
    // Valid input is not necessarily a correct answer.
    bool correct = answer == first + second;
    Console.ForegroundColor = correct ? ConsoleColor.Green : ConsoleColor.Yellow;
    if (correct)
    {
        score++;
        Console.WriteLine("Great work! Correct!");
    }
    else
        Console.WriteLine($"Good try! The answer is {first + second}.");
    Console.ResetColor();
}
Console.WriteLine($"Well done! You scored {score} out of {QuestionCount}.");
Console.WriteLine("Accuracy: " + (100 * score / QuestionCount) + "%");
}
