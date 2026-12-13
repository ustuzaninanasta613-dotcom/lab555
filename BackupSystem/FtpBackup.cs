using Serilog;

namespace BackupSystem
{
    public class FtpBackup : IBackupDestination
    {
        private readonly string _ftpFolder; // эмуляция FTP-каталога

        public bool ForceUnavailable { get; set; } = false;

        public string Name => "FTP-сервер";

        public FtpBackup(string ftpFolder = @"C:\Backups\Ftp_Simulated")
        {
            _ftpFolder = ftpFolder;
        }

        public bool IsAvailable()
        {
            if (ForceUnavailable) return false;

            return true;
        }

        public string Save(string data)
        {
            Directory.CreateDirectory(_ftpFolder);
            string id = "ftp-" + Guid.NewGuid();

            // Реальная реализация: FtpWebRequest с методом STOR
            File.WriteAllText(Path.Combine(_ftpFolder, id + ".ftp"), data);
            Log.Information("[{Destination}] записан файл {Id}", Name, id);
            return id;
        }

        public string Restore(string id)
        {
            string filePath = Path.Combine(_ftpFolder, id + ".ftp");
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл {id} не найден на FTP");

            Log.Information("[{Destination}] прочитан файл {Id}", Name, id);
            return File.ReadAllText(filePath);
        }
    }
}