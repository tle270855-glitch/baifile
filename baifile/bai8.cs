using System;
using System.IO;

class Program8
{
    static void Main()
    {
        string source = "oldname.txt";
        string destination = "newname.txt";

        File.WriteAllText(source, "File moved.");

        File.Move(source, destination);

        Console.WriteLine("File renamed successfully.");
    }
}