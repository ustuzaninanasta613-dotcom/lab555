using Serilog;

namespace BackupSystem
{
    public class LocalBackup : IBackupDestination
    {
        private readonly string _folderPath;

        public bool ForceUnavailable { get; set; } = false;

        public string Name => "Локальный диск";

        public LocalBackup(string folderPath = @"C:\Backups\Local")
        {
            _folderPath = folderPath;
        }

        public bool IsAvailable()
        {
            if (ForceUnavailable) return false;

            try
            {
                Directory.CreateDirectory(_folderPath);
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
            Directory.CreateDirectory(_folderPath);
            string id = Guid.NewGuid().ToString();
            string filePath = Path.Combine(_folderPath, id + ".bak");
            File.WriteAllText(filePath, data);
            Log.Information("[{Destination}] записан файл {Id}", Name, id);
            return id;
        }

        public string Restore(string id)
        {
            string filePath = Path.Combine(_folderPath, id + ".bak");
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Бэкап с id={id} не найден в {_folderPath}");
            Log.Information("[{Destination}] прочитан файл {Id}", Name, id);
            return File.ReadAllText(filePath);
        }
    }
}