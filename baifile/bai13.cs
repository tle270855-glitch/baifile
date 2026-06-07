using System;
using System.IO;

class Program13
{
    static void Main()
    {
        string path = "data.txt";

        int count = File.ReadAllLines(path).Length;

        Console.WriteLine("Number of lines: " + count);
    }
}