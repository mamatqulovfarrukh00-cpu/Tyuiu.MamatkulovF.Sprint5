using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание InPutDataFileTask7V12 ===");
        Console.Write("Введите полный путь к входному файлу (например: C:\\DataSprint5\\InPutDataFileTask7V12.txt): ");

        string inputPath = Console.ReadLine();

        if (!File.Exists(inputPath))
        {
            Console.WriteLine("❌ Файл не найден!");
            Console.ReadKey();
            return;
        }

        string[] lines = File.ReadAllLines(inputPath, Encoding.UTF8);
        StringBuilder result = new StringBuilder();

        foreach (string line in lines)
        {
            if (!string.IsNullOrWhiteSpace(line) && char.IsLetter(line[0]))
            {
                result.Append(char.ToUpper(line[0]));
            }
        }

        string outputPath = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V12.txt");
        File.WriteAllText(outputPath, result.ToString(), Encoding.UTF8);

        Console.WriteLine($"\n✅ Результат сохранён в файл:\n{outputPath}");
        Console.WriteLine($"\nСодержимое файла:\n{result}");

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}