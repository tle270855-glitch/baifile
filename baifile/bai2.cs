using System;
using System.IO;

class Program2
{
    static void Main()
    {
        string path = "blankfile.txt";

        if (File.Exists(path))
        {
            File.Delete(path);
            Console.WriteLine("File deleted.");
        }
        else
        {
            Console.WriteLine("File not found.");
        }
    }
}