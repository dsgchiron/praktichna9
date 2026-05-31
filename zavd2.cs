using System;
using System.Text;

class Program
{
    static void Main()
    {
        string S = "один два три два чотири";
        string S1 = "два";
        string S2 = "п'ять";

        int lastIndex = S.LastIndexOf(S1);
        if (lastIndex != -1)
        {
            S = S.Remove(lastIndex, S1.Length).Insert(lastIndex, S2);
        }
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine($"Результат: {S}");
        Console.ReadKey();
    }
}