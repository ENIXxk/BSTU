    public class SASDiskInfo
    {
        private readonly SASLog logger;

        public SASDiskInfo()
        {
            logger = new SASLog();
        }

        public void GetFreeSpace(string driveName)
        {
            DriveInfo drive = new DriveInfo(driveName);
            Console.WriteLine($"Свободное место на диске {driveName}: {drive.AvailableFreeSpace} байтов");

            logger.WriteLog("GetFreeSpace", $"Диск: {driveName}");
        }

        public void GetFileSystem(string driveName)
        {
            DriveInfo drive = new DriveInfo(driveName);
            Console.WriteLine($"Файловая система диска {driveName}: {drive.DriveFormat}");

            logger.WriteLog("GetFileSystem", $"Диск: {driveName}");
        }

        public void GetAllDrivesInfo()
        {
            DriveInfo[] drives = DriveInfo.GetDrives();

            foreach (DriveInfo drive in drives)
            {
                Console.WriteLine($"Имя диска: {drive.Name}");
                Console.WriteLine($"Общий размер: {drive.TotalSize} байтов");
                Console.WriteLine($"Свободное место: {drive.TotalFreeSpace} байтов");
                Console.WriteLine($"Метка тома: {drive.VolumeLabel}");
                Console.WriteLine();

                logger.WriteLog("GetAllDrivesInfo", $"Диск: {drive.Name}");
            }
        }
    }