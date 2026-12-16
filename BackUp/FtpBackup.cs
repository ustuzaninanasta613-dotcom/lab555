// <copyright file="FtpBackup.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Backup
{
    /// <summary>
    /// FTP-хранилище (эмуляция папкой).
    /// </summary>
    public class FtpBackup : FileBackupDestinationBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FtpBackup"/> class.
        /// </summary>
        /// <param name="ftpFolder">Папка-эмуляция FTP (по умолчанию — Документы\Backups\Ftp).</param>
        public FtpBackup(string ftpFolder = null)
            : base(ftpFolder ?? GetDefaultFolder("Ftp"), "ftp-", ".ftp")
        {
        }

        /// <inheritdoc/>
        public override string Name => "FTP-сервер";
    }
}