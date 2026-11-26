using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YampolskyMO.Sprint5.TaskReview.V30.Lib;

namespace Tyuiu.YampolskyMO.Sprint5.TaskReview.V30.Test;

[TestClass]
public class DataServiceTests
{
    [TestMethod]
    [DataRow("сегодня 12 завтра 4 послезавтра 34 и потом 4 5 6",
             "сегодня 12 завтра 9 послезавтра 34 и потом 9 9 9")]
    [DataRow("0, 8; 9\r\n10 404 07", "9, 9; 9\r\n10 404 07")]
    [DataRow("", "")]
    public void LoadDataAndSave_ReplacesOnlySingleDigitNumbers(string input, string expected)
    {
        string inputPath = Path.GetTempFileName();
        string? resultPath = null;
        try
        {
            File.WriteAllText(inputPath, input);
            resultPath = new DataService().LoadDataAndSave(inputPath);
            Assert.AreEqual("OutPutDataFileTask7V30.txt", Path.GetFileName(resultPath));
            Assert.AreEqual(expected, File.ReadAllText(resultPath));
            Assert.AreEqual(input, File.ReadAllText(inputPath));
        }
        finally
        {
            File.Delete(inputPath);
            if (resultPath is not null)
            {
                File.Delete(resultPath);
                Directory.Delete(Path.GetDirectoryName(resultPath)!);
            }
        }
    }
}
