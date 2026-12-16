// <copyright file="BackupResult.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Backup
{
    /// <summary>
    /// Результат сохранения бэкапа в одно хранилище.
    /// </summary>
    public class BackupResult
    {
        /// <summary>
        /// Gets or sets имя хранилища.
        /// </summary>
        public string DestinationName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets идентификатор бэкапа.
        /// </summary>
        public string Id { get; set; } = "-";

        /// <summary>
        /// Gets or sets a value indicating whether копирование выполнено успешно.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Gets or sets сообщение о результате.
        /// </summary>
        public string Message { get; set; } = string.Empty;
    }
}