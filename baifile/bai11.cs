using System;
using System.IO;
using System.Linq;

class Program11
{
    static void Main()
    {
        int n = 2;
        string path = "nlines.txt";

        File.WriteAllLines(path, new string[]
        {
            "One",
            "Two",
            "Three",
            "Four",
            "Five"
        });

        var lastLines = File.ReadLines(path)
                            .TakeLast(n);

        foreach (var line in lastLines)
        {
            Console.WriteLine(line);
        }
    }
}