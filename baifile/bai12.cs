using System;
using System.IO;

class Program12
{
    static void Main()
    {
        string path = "data.txt";
        int lineNumber = 3;

        string[] lines = File.ReadAllLines(path);

        if (lineNumber <= lines.Length)
        {
            Console.WriteLine(lines[lineNumber - 1]);
        }
        else
        {
            Console.WriteLine("Line does not exist.");
        }
    }
}