// <copyright file="IBackupDestination.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Backup
{
    /// <summary>
    /// Интерфейс места хранения резервных копий.
    /// </summary>
    public interface IBackupDestination
    {
        /// <summary>
        /// Gets имя хранилища (например, «Локальный диск»).
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Проверяет, доступно ли хранилище.
        /// </summary>
        /// <returns><c>true</c>, если хранилище доступно.</returns>
        bool IsAvailable();

        /// <summary>
        /// Сохраняет данные в хранилище.
        /// </summary>
        /// <param name="data">Данные для резервного копирования.</param>
        /// <returns>Идентификатор созданного бэкапа.</returns>
        string Save(string data);

        /// <summary>
        /// Восстанавливает данные из хранилища.
        /// </summary>
        /// <param name="id">Идентификатор бэкапа.</param>
        /// <returns>Сохранённые данные.</returns>
        string Restore(string id);
    }
}