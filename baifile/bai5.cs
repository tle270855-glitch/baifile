using System;
using System.IO;

class Program5
{
    static void Main()
    {
        string path = "arrayfile.txt";

        string[] lines =
        {
            "Apple",
            "Banana",
            "Orange",
            "Mango"
        };

        File.WriteAllLines(path, lines);

        Console.WriteLine("Array written to file.");
    }
}