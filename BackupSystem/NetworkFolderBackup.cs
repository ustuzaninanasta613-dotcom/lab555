using Serilog;

namespace BackupSystem
{
    
    public class NetworkFolderBackup : IBackupDestination
    {
        private readonly string _networkPath;

        public bool ForceUnavailable { get; set; } = false;

        public string Name => "Сетевая папка";

        public NetworkFolderBackup(string networkPath = @"C:\Backups\NetworkFolder_Simulated")
        {
            _networkPath = networkPath;
        }

        public bool IsAvailable()
        {
            if (ForceUnavailable) return false;

            try
            {
                Directory.CreateDirectory(_networkPath);
                return true;
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "[{Destination}] папка недоступна", Name);
                return false;
            }
        }

        public string Save(string data)
        {
            Directory.CreateDirectory(_networkPath);
            string id = "net-" + Guid.NewGuid();
            File.WriteAllText(Path.Combine(_networkPath, id + ".net"), data);
            Log.Information("[{Destination}] записан файл {Id}", Name, id);
            return id;
        }

        public string Restore(string id)
        {
            string filePath = Path.Combine(_networkPath, id + ".net");
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл {id} не найден в сетевой папке");
            Log.Information("[{Destination}] прочитан файл {Id}", Name, id);
            return File.ReadAllText(filePath);
        }
    }
}