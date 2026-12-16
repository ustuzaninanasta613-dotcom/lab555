// <copyright file="BackupManager.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Backup
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Serilog;

    /// <summary>
    /// Менеджер резервного копирования: сохраняет данные во все доступные хранилища.
    /// </summary>
    public class BackupManager
    {
        private readonly List<IBackupDestination> destinations;

        /// <summary>
        /// Initializes a new instance of the <see cref="BackupManager"/> class.
        /// </summary>
        /// <param name="destinations">Список хранилищ (внедрение зависимостей).</param>
        public BackupManager(List<IBackupDestination> destinations)
        {
            this.destinations = destinations ?? new List<IBackupDestination>();
        }

        /// <summary>
        /// Gets список подключённых хранилищ.
        /// </summary>
        public IReadOnlyList<IBackupDestination> Destinations => this.destinations;

        /// <summary>
        /// Сохраняет данные во все доступные хранилища.
        /// </summary>
        /// <param name="data">Данные для резервного копирования.</param>
        /// <returns>Результаты по каждому хранилищу.</returns>
        public List<BackupResult> BackupToAll(string data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            Log.Information("BackupManager: запуск копирования, хранилищ: {Count}", this.destinations.Count);

            if (data.Length == 0)
            {
                Log.Warning("BackupManager: переданы пустые данные");
            }

            var results = new List<BackupResult>();
            foreach (IBackupDestination destination in this.destinations)
            {
                results.Add(this.BackupToDestination(destination, data));
            }

            Log.Information(
                "BackupManager: копирование завершено, успешно {Ok} из {Total}",
                results.Count(r => r.Success),
                results.Count);

            return results;
        }

        /// <summary>
        /// Восстанавливает данные из указанного хранилища.
        /// </summary>
        /// <param name="destination">Хранилище.</param>
        /// <param name="id">Идентификатор бэкапа.</param>
        /// <returns>Восстановленные данные.</returns>
        public string RestoreFrom(IBackupDestination destination, string id)
        {
            if (destination == null)
            {
                throw new ArgumentNullException(nameof(destination));
            }

            Log.Information("BackupManager: восстановление из «{Destination}»", destination.Name);

            if (!destination.IsAvailable())
            {
                Log.Warning("BackupManager: хранилище «{Destination}» недоступно", destination.Name);
                throw new InvalidOperationException($"Хранилище «{destination.Name}» недоступно.");
            }

            string data = destination.Restore(id);
            Log.Debug("BackupManager: восстановлено символов: {Length}", data.Length);
            return data;
        }

        private static bool IsExpectedStorageError(Exception ex)
        {
            return ex is IOException
                || ex is UnauthorizedAccessException
                || ex is ArgumentException
                || ex is NotSupportedException;
        }

        private BackupResult BackupToDestination(IBackupDestination destination, string data)
        {
            var result = new BackupResult { DestinationName = destination.Name };

            try
            {
                if (!destination.IsAvailable())
                {
                    Log.Warning("BackupManager: «{Destination}» недоступно", destination.Name);
                    result.Message = "Недоступно";
                    return result;
                }

                result.Id = destination.Save(data);
                result.Success = true;
                result.Message = "OK";
                Log.Debug("BackupManager: «{Destination}» — сохранено, id={Id}", destination.Name, result.Id);
            }
            catch (Exception ex) when (IsExpectedStorageError(ex))
            {
                Log.Error(ex, "BackupManager: ошибка хранилища «{Destination}»", destination.Name);
                result.Message = ex.Message;
            }
            catch (Exception ex)
            {
                // Намеренно общий catch: сбой одного хранилища (например, SDK облака) не должен
                // останавливать копирование в остальные. Ошибка логируется.
                Log.Error(ex, "BackupManager: непредвиденная ошибка в «{Destination}»", destination.Name);
                result.Message = "Непредвиденная ошибка: " + ex.Message;
            }

            return result;
        }
    }
}