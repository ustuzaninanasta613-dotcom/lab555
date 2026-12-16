// <copyright file="LocalBackup.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Backup
{
    /// <summary>
    /// Хранилище на локальном диске.
    /// </summary>
    public class LocalBackup : FileBackupDestinationBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LocalBackup"/> class.
        /// </summary>
        /// <param name="folderPath">Папка хранилища (по умолчанию — Документы\Backups\Local).</param>
        public LocalBackup(string folderPath = null)
            : base(folderPath ?? GetDefaultFolder("Local"), string.Empty, ".bak")
        {
        }

        /// <inheritdoc/>
        public override string Name => "Локальный диск";
    }
}