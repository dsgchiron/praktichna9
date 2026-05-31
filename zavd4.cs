using System;
using System.Text;

class Program
{
    static void Main()
    {
        string text = "мама тато дід баба";
        string[] textWords = text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        string[] resultWords = new string[(textWords.Length + 1) / 2];
        int resIndex = 0;

        for (int i = 0; i < textWords.Length; i++)
        {
            if (i % 2 == 0)
            {
                char[] chars = textWords[i].ToCharArray();
                Array.Reverse(chars);
                string reversed = new string(chars).ToLower();

                if (reversed.Length > 0)
                {
                    reversed = char.ToUpper(reversed[0]) + reversed.Substring(1);
                }
                resultWords[resIndex++] = reversed;
            }
        }

        string finalSentence = string.Join(" ", resultWords);
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine($"Результат: {finalSentence}");
        Console.ReadKey();
    }
}