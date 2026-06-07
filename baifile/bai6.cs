using System;
using System.IO;

class Program6
{
    static void Main()
    {
        string path = "sample.txt";

        File.AppendAllText(path,
            "\nThis text is appended.");

        Console.WriteLine("Text appended.");
    }
}