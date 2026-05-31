using System;
using System.Text;

class Program
{
    static void Main()
    {
        string sentence = "абракадабра кіт око собака вікно";
        string[] words = sentence.Split(new char[] { ' ', ',', '.' }, StringSplitOptions.RemoveEmptyEntries);
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        Console.Write("Результат: ");
        foreach (string word in words)
        {
            if (word.Length > 1)
            {
                char firstChar = char.ToLower(word[0]);
                if (word.ToLower().IndexOf(firstChar, 1) != -1)
                {
                    Console.Write(word + " ");
                }
            }
        }
        Console.WriteLine();
        Console.ReadKey();
    }
}