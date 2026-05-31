using System;
using System.Text;

class Program
{
    static void Main()
    {
        string s1 = "Це тестовий рядок. Тут є ще крапки.";
        char letter = 'т';

        int dotIndex = s1.IndexOf('.');
        int searchEnd = dotIndex != -1 ? dotIndex : s1.Length;

        int count = 0;
        for (int i = 0; i < searchEnd; i++)
        {
            if (char.ToLower(s1[i]) == char.ToLower(letter))
            {
                count++;
            }
        }
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine($"Літера '{letter}' до першої крапки зустрічається {count} разів.");
        Console.ReadKey();
    }
}