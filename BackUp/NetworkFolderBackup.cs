// <copyright file="NetworkFolderBackup.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Backup
{
    /// <summary>
    /// Хранилище в сетевой папке (эмуляция папкой).
    /// </summary>
    public class NetworkFolderBackup : FileBackupDestinationBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NetworkFolderBackup"/> class.
        /// </summary>
        /// <param name="networkPath">Путь к сетевой папке (по умолчанию — Документы\Backups\NetworkFolder).</param>
        public NetworkFolderBackup(string networkPath = null)
            : base(networkPath ?? GetDefaultFolder("NetworkFolder"), "net-", ".net")
        {
        }

        /// <inheritdoc/>
        public override string Name => "Сетевая папка";
    }
}