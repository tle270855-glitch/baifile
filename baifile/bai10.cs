using System;
using System.IO;

class Program10
{
    static void Main()
    {
        string path = "lastline.txt";

        File.WriteAllLines(path, new string[]
        {
            "Line 1",
            "Line 2",
            "Line 3"
        });

        string[] lines = File.ReadAllLines(path);

        Console.WriteLine("Last Line: " +
                          lines[lines.Length - 1]);
    }
}