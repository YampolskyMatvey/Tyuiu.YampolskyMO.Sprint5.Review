using System.Text;
using Tyuiu.YampolskyMO.Sprint5.TaskReview.V30.Lib;

namespace Tyuiu.YampolskyMO.Sprint5.TaskReview.V30;

internal class Program
{
    private static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.Title = "Спринт #5 | Выполнил: Ямпольский М. О. | ИИПб-26-1";
        const string fileName = "InPutDataFileTask7V30.txt";
        string standardPath = Path.Combine(Path.GetPathRoot(Environment.SystemDirectory) ?? AppContext.BaseDirectory, "DataSprint5", fileName);
        string inputPath = args.Length > 0 ? Path.GetFullPath(args[0])
            : File.Exists(standardPath) ? standardPath : Path.Combine(AppContext.BaseDirectory, fileName);

        Line();
        Row("Спринт #5");
        Row("Тема: Работа с текстовыми файлами");
        Row("Вариант #30");
        Row("Выполнил: Ямпольский Матвей Олегович | ИИПб-26-1");
        Line();
        Row("УСЛОВИЕ:");
        Row("Заменить все однозначные числа в файле на 9.");
        Row("Сохранить результат в OutPutDataFileTask7V30.txt.");
        Line();
        Row("ИСХОДНЫЕ ДАННЫЕ:");
        Line();
        Console.WriteLine(inputPath);
        try
        {
            string outputPath = new DataService().LoadDataAndSave(inputPath);
            Line();
            Row("РЕЗУЛЬТАТ:");
            Line();
            Console.WriteLine(File.ReadAllText(outputPath));
            Console.WriteLine("Файл сохранён: " + outputPath);
            return 0;
        }
        catch (IOException ex)
        {
            Console.Error.WriteLine("Ошибка работы с файлом: " + ex.Message);
            return 1;
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.Error.WriteLine("Нет доступа к файлу: " + ex.Message);
            return 1;
        }
    }

    private static void Line() => Console.WriteLine(new string('*', 76));
    private static void Row(string text) => Console.WriteLine("* " + text.PadRight(72) + " *");
}
