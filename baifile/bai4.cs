using System;
using System.IO;

class Program4
{
    static void Main()
    {
        string path = "readfile.txt";

        File.WriteAllText(path, "This is a sample text file.");

        string content = File.ReadAllText(path);

        Console.WriteLine(content);
    }
}