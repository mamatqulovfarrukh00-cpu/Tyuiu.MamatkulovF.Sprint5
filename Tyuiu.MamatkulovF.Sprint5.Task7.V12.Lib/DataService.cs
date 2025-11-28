using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.MamatkulovF.Sprint5.Task7.V12.Lib
{
    public class DataService : ISprint5Task7V12
    {
        public string LoadDataAndSave(string path)
        {
            if (!File.Exists(path))
            {
                return "Файл не найден!";
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            StringBuilder result = new StringBuilder();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                char firstChar = line[0];
                if (char.IsLetter(firstChar))
                {
                    result.Append(char.ToUpper(firstChar));
                }
            }

            string tempDir = Path.GetTempPath();
            string outputPath = Path.Combine(tempDir, "OutPutDataFileTask7V12.txt");
            File.WriteAllText(outputPath, result.ToString(), Encoding.UTF8);

            return outputPath;
        }
    }
}


