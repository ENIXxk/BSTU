public class SASFileInfo
{
    private readonly SASLog logger;

    public SASFileInfo()
    {
        logger = new SASLog();
    }

    public void PrintFullPath(string filePath)
    {
        try
        {
            string fullPath = Path.GetFullPath(filePath);
            Console.WriteLine($"Полный путь файла: {fullPath}");

            logger.WriteLog("PrintFullPath", $"Файл: {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    public void PrintFileInfo(string filePath)
    {
        try
        {
            FileInfo fileInfo = new FileInfo(filePath);
            Console.WriteLine($"Имя файла: {fileInfo.Name}");
            Console.WriteLine($"Расширение файла: {fileInfo.Extension}");
            Console.WriteLine($"Размер файла: {fileInfo.Length} байтов");

            logger.WriteLog("PrintFileInfo", $"Файл: {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    public void PrintFileDates(string filePath)
    {
        try
        {
            FileInfo fileInfo = new FileInfo(filePath);
            Console.WriteLine($"Дата создания файла: {fileInfo.CreationTime}");
            Console.WriteLine($"Дата последнего изменения файла: {fileInfo.LastWriteTime}");

            logger.WriteLog("PrintFileDates", $"Файл: {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}