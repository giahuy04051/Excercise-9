class FileOperations
{
    static string basePath = @"I:\Temp\";

    static void Main()
    {
        Directory.CreateDirectory(basePath);

        CreateBlankFile("blank.txt");
        RemoveFile("blank.txt");
        CreateFileWithText("textfile.txt", "Hello, world!");
        ReadTextFile("textfile.txt");
        WriteArrayToFile("arrayfile.txt", new string[] { "Line 1", "Line 2", "Line 3" });
        AppendTextToFile("textfile.txt", "\nAppended text.");
        CopyFileAndDisplay("textfile.txt", "copiedfile.txt");
        MoveFile("copiedfile.txt", "movedfile.txt");
        ReadFirstLine("arrayfile.txt");
        CreateAndReadLastLine("lastline.txt", new string[] { "First", "Second", "Third" });
        CreateAndReadLastNLines("lastnlines.txt", new string[] { "One", "Two", "Three", "Four", "Five" }, 3);
        ReadSpecificLine("arrayfile.txt", 2);
        CountLines("arrayfile.txt");
        PrintFolderStructure(basePath);
        CharacterStatistics("textfile.txt");
    }

    static void CreateBlankFile(string filename)
    {
        File.Create(Path.Combine(basePath, filename)).Close();
    }

    static void RemoveFile(string filename)
    {
        string path = Path.Combine(basePath, filename);
        if (File.Exists(path)) File.Delete(path);
    }

    static void CreateFileWithText(string filename, string text)
    {
        File.WriteAllText(Path.Combine(basePath, filename), text);
    }

    static void ReadTextFile(string filename)
    {
        string content = File.ReadAllText(Path.Combine(basePath, filename));
        Console.WriteLine("File Content:\n" + content);
    }

    static void WriteArrayToFile(string filename, string[] lines)
    {
        File.WriteAllLines(Path.Combine(basePath, filename), lines);
    }

    static void AppendTextToFile(string filename, string text)
    {
        File.AppendAllText(Path.Combine(basePath, filename), text);
    }

    static void CopyFileAndDisplay(string source, string destination)
    {
        string srcPath = Path.Combine(basePath, source);
        string destPath = Path.Combine(basePath, destination);
        File.Copy(srcPath, destPath, true);
        Console.WriteLine("Copied Content:\n" + File.ReadAllText(destPath));
    }

    static void MoveFile(string source, string destination)
    {
        string srcPath = Path.Combine(basePath, source);
        string destPath = Path.Combine(basePath, destination);
        File.Move(srcPath, destPath);
    }

    static void ReadFirstLine(string filename)
    {
        string firstLine = File.ReadLines(Path.Combine(basePath, filename)).FirstOrDefault();
        Console.WriteLine("First Line: " + firstLine);
    }

    static void CreateAndReadLastLine(string filename, string[] lines)
    {
        WriteArrayToFile(filename, lines);
        string lastLine = File.ReadLines(Path.Combine(basePath, filename)).LastOrDefault();
        Console.WriteLine("Last Line: " + lastLine);
    }

    static void CreateAndReadLastNLines(string filename, string[] lines, int n)
    {
        WriteArrayToFile(filename, lines);
        var lastN = File.ReadLines(Path.Combine(basePath, filename)).Reverse().Take(n).Reverse();
        Console.WriteLine($"Last {n} Lines:");
        foreach (var line in lastN) Console.WriteLine(line);
    }

    static void ReadSpecificLine(string filename, int lineNumber)
    {
        var lines = File.ReadLines(Path.Combine(basePath, filename)).ToList();
        if (lineNumber > 0 && lineNumber <= lines.Count)
            Console.WriteLine($"Line {lineNumber}: " + lines[lineNumber - 1]);
        else
            Console.WriteLine("Invalid line number.");
    }

    static void CountLines(string filename)
    {
        int count = File.ReadLines(Path.Combine(basePath, filename)).Count();
        Console.WriteLine("Total Lines: " + count);
    }

    static void PrintFolderStructure(string folderPath)
    {
        Console.WriteLine("Folder Structure:");
        foreach (var file in Directory.GetFiles(folderPath))
            Console.WriteLine("File: " + Path.GetFileName(file));
        foreach (var dir in Directory.GetDirectories(folderPath))
            Console.WriteLine("Directory: " + Path.GetFileName(dir));
    }

    static void CharacterStatistics(string filename)
    {
        string content = File.ReadAllText(Path.Combine(basePath, filename));
        var stats = content.GroupBy(c => c)
                           .Where(g => char.IsLetterOrDigit(g.Key))
                           .ToDictionary(g => g.Key, g => g.Count());

        Console.WriteLine("Character Statistics:");
        foreach (var kvp in stats.OrderBy(k => k.Key))
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
    }
}