using System;
using System.IO;

class Program9
{
    static void Main()
    {
        string path = "data.txt";

        string firstLine = File.ReadLines(path).First();

        Console.WriteLine("First Line: " + firstLine);
    }
}