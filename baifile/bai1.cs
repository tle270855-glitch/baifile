using System;
using System.IO;

class Program1
{
    static void Main()
    {
        string path = "blankfile.txt";

        File.Create(path).Close();

        Console.WriteLine("Blank file created.");
    }
}
