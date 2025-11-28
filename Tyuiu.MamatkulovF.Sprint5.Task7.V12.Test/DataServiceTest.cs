using System;
using System.IO;
using System.Text;
using Tyuiu.MamatkulovF.Sprint5.Task7.V12.Lib;


public class DataServiceTest
{
    [Fact]
    public void Test_LoadDataAndSave_CreatesCorrectOutput()
    {
        string tempInput = Path.GetTempFileName();
        string testData = @"Привет
мир
Как дела?
Сегодня отличный день!
";

        File.WriteAllText(tempInput, testData, Encoding.UTF8);

        DataService service = new DataService();
        string resultPath = service.LoadDataAndSave(tempInput);

        Assert.IsTrue(File.Exists(resultPath));
        string outputContent = File.ReadAllText(resultPath, Encoding.UTF8);
        Assert.AreEqual("ПМКС", outputContent);

        File.Delete(tempInput);
        File.Delete(resultPath);
    }
}