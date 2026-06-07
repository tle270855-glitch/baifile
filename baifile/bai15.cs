using System;
using System.IO;

class Program15
{
    static void Main()
    {
        string path = "sample.txt";

        string text = File.ReadAllText(path);

        int letters = 0;
        int digits = 0;

        foreach (char ch in text)
        {
            if (char.IsLetter(ch))
                letters++;

            if (char.IsDigit(ch))
                digits++;
        }

        Console.WriteLine("Letters : " + letters);
        Console.WriteLine("Digits  : " + digits);
    }
}