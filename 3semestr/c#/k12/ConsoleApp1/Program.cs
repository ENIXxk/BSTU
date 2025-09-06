public class Program
{
    public static void Main()
    {
        Console.WriteLine("---------------------------------");

        SASDiskInfo diskInfo = new SASDiskInfo();

        diskInfo.GetFreeSpace("C:");

        diskInfo.GetFileSystem("C:");

        diskInfo.GetAllDrivesInfo();
        Console.WriteLine("---------------------------------");

        string filePath = "D:\\labs\\3semestr\\c#\\k12\\LOGS\\Buffer.txt";

        SASFileInfo fileInfo = new SASFileInfo();

        fileInfo.PrintFullPath(filePath);
        fileInfo.PrintFileInfo(filePath);
        Console.WriteLine("---------------------------------");

        string directoryPath = "D:";

        SASDirInfo dirInfo = new SASDirInfo();

        dirInfo.PrintFilesCount(directoryPath);
        dirInfo.PrintCreationTime(directoryPath);
        Console.WriteLine("---------------------------------");

        string diskPath = "D:\\labs\\3semestr\\c#\\k12\\FILES";
        SASFileManager fileManager = new SASFileManager(diskPath);
        fileManager.ExecuteActions();
        Console.WriteLine("---------------------------------");

        SASLog logger = new SASLog();
        DateTime fromDate = new DateTime(2024, 12, 11, 19, 0, 0);
        DateTime toDate = new DateTime(2024, 12, 12, 20, 0, 0);
        logger.SearchLogByDateTime(fromDate, toDate);
        Console.WriteLine("---------------------------------");

        int entryCount = logger.GetLogEntryCount();
        Console.WriteLine($"Количество записей в лог-файле: {entryCount}");
        Console.WriteLine("---------------------------------");
    }
}