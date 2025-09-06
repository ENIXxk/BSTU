using System.IO.Compression;

public class SASFileManager
{
    private string diskPath;
    private readonly SASLog logger;

    public SASFileManager()
    {
        logger = new SASLog();
    }

    public SASFileManager(string diskPath)
    {
        this.diskPath = diskPath;
        logger = new SASLog();
    }

    public void ExecuteActions()
    {
        string inspectDirPath = Path.Combine(diskPath, "SASInspect");
        Directory.CreateDirectory(inspectDirPath);
        logger.WriteLog("ExecuteActions", $"Created directory: {inspectDirPath}");

        string dirInfoFilePath = Path.Combine(inspectDirPath, "SASdirinfo.txt");
        SaveDirectoryInfoToFile(dirInfoFilePath);
        logger.WriteLog("ExecuteActions", $"Saved directory info to file: {dirInfoFilePath}");

        string copiedFilePath = CopyAndRenameFile(dirInfoFilePath);
        logger.WriteLog("ExecuteActions", $"Copied and renamed file: {dirInfoFilePath} to {copiedFilePath}");

        DeleteFile(dirInfoFilePath);
        logger.WriteLog("ExecuteActions", $"Deleted file: {dirInfoFilePath}");

        string filesDirPath = Path.Combine(diskPath, "SASFiles");
        Directory.CreateDirectory(filesDirPath);
        logger.WriteLog("ExecuteActions", $"Created directory: {filesDirPath}");

        string extension = GetUserInput("Enter file extension:");
        logger.WriteLog("ExecuteActions", $"User entered file extension: {extension}");
        CopyFilesByExtension(extension, filesDirPath);
        logger.WriteLog("ExecuteActions", $"Copied files with extension: {extension} to directory: {filesDirPath}");

        string archiveFilePath = Path.Combine(inspectDirPath, "SASFiles.zip");
        CreateArchive(filesDirPath, archiveFilePath);
        logger.WriteLog("ExecuteActions", $"Created archive: {archiveFilePath}");

        string extractionDirPath = Path.Combine(diskPath, "SASDestination");
        ExtractArchive(archiveFilePath, extractionDirPath);
        logger.WriteLog("ExecuteActions", $"Extracted archive: {archiveFilePath} to directory: {extractionDirPath}");
    }

    private void SaveDirectoryInfoToFile(string filePath)
    {
        string[] directoryContents = Directory.GetFileSystemEntries(diskPath);
        File.WriteAllLines(filePath, directoryContents);
    }

    private string CopyAndRenameFile(string sourceFilePath)
    {
        string destinationFilePath = Path.Combine(diskPath, "SASdirinfo_copy.txt");
        File.Copy(sourceFilePath, destinationFilePath);
        return destinationFilePath;
    }

    private void DeleteFile(string filePath)
    {
        File.Delete(filePath);
    }

    private void CopyFilesByExtension(string extension, string destinationDirPath)
    {
        string[] files = Directory.GetFiles(diskPath, $"*.{extension}");
        foreach (string file in files)
        {
            string fileName = Path.GetFileName(file);
            string destinationFilePath = Path.Combine(destinationDirPath, fileName);
            File.Copy(file, destinationFilePath);
        }
    }

    private void CreateArchive(string sourceDirPath, string archiveFilePath)
    {
        ZipFile.CreateFromDirectory(sourceDirPath, archiveFilePath);
    }

    private void ExtractArchive(string archiveFilePath, string destinationDirPath)
    {
        ZipFile.ExtractToDirectory(archiveFilePath, destinationDirPath);
    }

    private static string GetUserInput(string message)
    {
        Console.WriteLine(message);
        return Console.ReadLine();
    }
}
