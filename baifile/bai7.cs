using System;
using System.IO;

class Program7
{
    static void Main()
    {
        string source = "original.txt";
        string destination = "copy.txt";

        File.WriteAllText(source, "Hello World!");

        File.Copy(source, destination, true);

        Console.WriteLine(File.ReadAllText(destination));
    }
}