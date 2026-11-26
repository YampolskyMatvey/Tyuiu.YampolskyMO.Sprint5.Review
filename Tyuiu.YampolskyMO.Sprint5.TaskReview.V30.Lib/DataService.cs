using System.Text.RegularExpressions;

namespace Tyuiu.YampolskyMO.Sprint5.TaskReview.V30.Lib;

public class DataService
{
    public string LoadDataAndSave(string path)
    {
        string content = File.ReadAllText(path);
        string result = Regex.Replace(content, @"(?<![0-9])[0-9](?![0-9])", "9");
        string directory = Path.Combine(Path.GetTempPath(), "Tyuiu.Sprint5.V30", Path.GetRandomFileName());
        Directory.CreateDirectory(directory);
        string outputPath = Path.Combine(directory, "OutPutDataFileTask7V30.txt");
        File.WriteAllText(outputPath, result);
        return outputPath;
    }
}
