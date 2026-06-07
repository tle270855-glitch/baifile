using System;
using System.IO;

class Program3
{
    static void Main()
    {
        string path = "sample.txt";

        File.WriteAllText(path, "Welcome to C# File Handling.");

        Console.WriteLine("Text written successfully.");
    }
}