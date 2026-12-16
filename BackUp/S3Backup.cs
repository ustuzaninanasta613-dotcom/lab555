// <copyright file="S3Backup.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Backup
{
    /// <summary>
    /// Облачное хранилище S3 (эмуляция папкой).
    /// </summary>
    public class S3Backup : FileBackupDestinationBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="S3Backup"/> class.
        /// </summary>
        /// <param name="bucketFolder">Папка-эмуляция бакета (по умолчанию — Документы\Backups\S3).</param>
        public S3Backup(string bucketFolder = null)
            : base(bucketFolder ?? GetDefaultFolder("S3"), "s3-", ".s3")
        {
        }

        /// <inheritdoc/>
        public override string Name => "Облако (S3)";
    }
}