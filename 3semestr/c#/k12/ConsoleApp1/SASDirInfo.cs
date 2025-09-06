public class SASDirInfo
{
    private readonly SASLog logger;

    public SASDirInfo()
    {
        logger = new SASLog();
    }

    public void PrintFilesCount(string directoryPath)
    {
        try
        {
            string[] files = Directory.GetFiles(directoryPath);
            int fileCount = files.Length;
            Console.WriteLine($"Количество файлов: {fileCount}");

            logger.WriteLog("PrintFilesCount", $"Директория: {directoryPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    public void PrintCreationTime(string directoryPath)
    {
        try
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(directoryPath);
            DateTime creationTime = directoryInfo.CreationTime;
            Console.WriteLine($"Время создания: {creationTime}");

            logger.WriteLog("PrintCreationTime", $"Директория: {directoryPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    public void PrintSubdirectoriesCount(string directoryPath)
    {
        try
        {
            string[] subdirectories = Directory.GetDirectories(directoryPath);
            int subdirectoryCount = subdirectories.Length;
            Console.WriteLine($"Количество поддиректорий: {subdirectoryCount}");

            logger.WriteLog("PrintSubdirectoriesCount", $"Директория: {directoryPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    public void PrintParentDirectories(string directoryPath)
    {
        try
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(directoryPath);
            DirectoryInfo parentDirectory = directoryInfo.Parent;
            while (parentDirectory != null)
            {
                Console.WriteLine($"Родительская директория: {parentDirectory.FullName}");
                parentDirectory = parentDirectory.Parent;
            }

            logger.WriteLog("PrintParentDirectories", $"Директория: {directoryPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}