using Serilog;

namespace BackupSystem
{
    public class BackupManager
    {
        private readonly List<IBackupDestination> _destinations;

        public IReadOnlyList<IBackupDestination> Destinations => _destinations;

        public BackupManager(IEnumerable<IBackupDestination> destinations)
        {
            if (destinations == null)
                throw new ArgumentNullException(nameof(destinations));

            _destinations = new List<IBackupDestination>(destinations);
        }

        public List<BackupResult> BackupToAll(string data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            var results = new List<BackupResult>();

            foreach (var dest in _destinations)
            {
                var result = new BackupResult { DestinationName = dest.Name };

                if (!dest.IsAvailable())
                {
                    result.Success = false;
                    result.Message = "Хранилище недоступно";
                    Log.Warning("Хранилище {Destination} недоступно, пропущено", dest.Name);
                }
                else
                {
                    try
                    {
                        result.Id = dest.Save(data);
                        result.Success = true;
                        result.Message = "OK";
                        Log.Information("Бэкап сохранён в {Destination}, id={BackupId}", dest.Name, result.Id);
                    }
                    catch (Exception ex)
                    {
                        result.Success = false;
                        result.Message = "Ошибка: " + ex.Message;
                        Log.Error(ex, "Ошибка сохранения в {Destination}", dest.Name);
                    }
                }

                results.Add(result);
            }

            return results;
        }

        public string RestoreFrom(IBackupDestination destination, string id)
        {
            if (destination == null)
                throw new ArgumentNullException(nameof(destination));
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Не указан id бэкапа", nameof(id));
            if (!destination.IsAvailable())
                throw new InvalidOperationException($"Хранилище \"{destination.Name}\" недоступно");

            Log.Information("Восстановление из {Destination}, id={BackupId}", destination.Name, id);
            return destination.Restore(id);
        }
    }
}