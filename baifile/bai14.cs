using System;
using System.IO;

class Program14
{
    static void DisplayDirectory(string path, int level)
    {
        string indent = new string(' ', level * 2);

        foreach (string dir in Directory.GetDirectories(path))
        {
            Console.WriteLine(indent + "[DIR] " +
                              Path.GetFileName(dir));

            DisplayDirectory(dir, level + 1);
        }

        foreach (string file in Directory.GetFiles(path))
        {
            Console.WriteLine(indent + Path.GetFileName(file));
        }
    }

    static void Main()
    {
        string folderPath = @"C:\TestFolder";

        DisplayDirectory(folderPath, 0);
    }
}