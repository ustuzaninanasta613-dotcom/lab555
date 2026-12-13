using Serilog;
namespace BackupSystem
{
    
    public class S3Backup : IBackupDestination
    {
        private readonly string _bucketFolder;

        public bool ForceUnavailable { get; set; } = false;

        public string Name => "Облако (S3)";

        public S3Backup(string bucketFolder = @"C:\Backups\S3_Simulated")
        {
            _bucketFolder = bucketFolder;
        }

        public bool IsAvailable()
        {
            if (ForceUnavailable) return false;

            return true;
        }

        public string Save(string data)
        {
            Directory.CreateDirectory(_bucketFolder);
            string id = "s3-" + Guid.NewGuid();

            File.WriteAllText(Path.Combine(_bucketFolder, id + ".s3"), data);
            Log.Information("[{Destination}] записан файл {Id}", Name, id);
            return id;
        }

        public string Restore(string id)
        {
            string filePath = Path.Combine(_bucketFolder, id + ".s3");
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Объект {id} не найден в S3");

            Log.Information("[{Destination}] прочитан файл {Id}", Name, id);
            return File.ReadAllText(filePath);
        }
    }
}