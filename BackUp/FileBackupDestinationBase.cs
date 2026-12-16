// <copyright file="FileBackupDestinationBase.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Backup
{
    using System;
    using System.IO;
    using System.Text;
    using Serilog;

    /// <summary>
    /// Базовый класс для хранилищ, которые хранят бэкап файлом в папке.
    /// </summary>
    public abstract class FileBackupDestinationBase : IBackupDestination
    {
        private readonly string folderPath;
        private readonly string idPrefix;
        private readonly string extension;

        /// <summary>
        /// Initializes a new instance of the <see cref="FileBackupDestinationBase"/> class.
        /// </summary>
        /// <param name="folderPath">Папка хранилища.</param>
        /// <param name="idPrefix">Префикс идентификатора бэкапа.</param>
        /// <param name="extension">Расширение файла бэкапа (с точкой).</param>
        protected FileBackupDestinationBase(string folderPath, string idPrefix, string extension)
        {
            this.folderPath = folderPath ?? throw new ArgumentNullException(nameof(folderPath));
            this.idPrefix = idPrefix ?? string.Empty;
            this.extension = extension ?? throw new ArgumentNullException(nameof(extension));
        }

        /// <inheritdoc/>
        public abstract string Name { get; }

        /// <summary>
        /// Gets or sets a value indicating whether хранилище принудительно считается недоступным.
        /// </summary>
        public bool ForceUnavailable { get; set; }

        /// <inheritdoc/>
        public bool IsAvailable()
        {
            if (this.ForceUnavailable)
            {
                Log.Debug("{Destination}: принудительно отключено", this.Name);
                return false;
            }

            try
            {
                Directory.CreateDirectory(this.folderPath);
                return true;
            }
            catch (Exception ex) when (ex is IOException
                || ex is UnauthorizedAccessException
                || ex is ArgumentException
                || ex is NotSupportedException)
            {
                Log.Warning(ex, "{Destination}: папка {Folder} недоступна", this.Name, this.folderPath);
                return false;
            }
        }

        /// <inheritdoc/>
        public string Save(string data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            Log.Information("{Destination}: сохранение резервной копии", this.Name);

            try
            {
                Directory.CreateDirectory(this.folderPath);
                string id = this.idPrefix + Guid.NewGuid();
                string path = this.BuildPath(id);
                File.WriteAllText(path, data, Encoding.UTF8);
                Log.Debug("{Destination}: записан файл {Path}, символов: {Length}", this.Name, path, data.Length);
                return id;
            }
            catch (UnauthorizedAccessException ex)
            {
                // Оборачиваем с контекстом; логируем на верхнем уровне (BackupManager), чтобы не дублировать лог.
                throw new IOException($"Нет прав доступа к хранилищу «{this.Name}».", ex);
            }
        }

        /// <inheritdoc/>
        public string Restore(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Идентификатор бэкапа не задан.", nameof(id));
            }

            if (id.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                Log.Warning("{Destination}: идентификатор содержит недопустимые символы", this.Name);
                throw new ArgumentException("Идентификатор содержит недопустимые символы.", nameof(id));
            }

            Log.Information("{Destination}: восстановление бэкапа {Id}", this.Name, id);

            string path = this.BuildPath(id);
            if (!File.Exists(path))
            {
                Log.Warning("{Destination}: бэкап {Id} не найден", this.Name, id);
                throw new FileNotFoundException($"Бэкап {id} не найден в хранилище «{this.Name}».", path);
            }

            try
            {
                string data = File.ReadAllText(path, Encoding.UTF8);
                Log.Debug("{Destination}: прочитано символов: {Length}", this.Name, data.Length);
                return data;
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new IOException($"Нет прав доступа к хранилищу «{this.Name}».", ex);
            }
        }

        /// <summary>
        /// Возвращает папку по умолчанию для хранилища.
        /// </summary>
        /// <param name="name">Имя вложенной папки.</param>
        /// <returns>Полный путь к папке.</returns>
        protected static string GetDefaultFolder(string name)
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "Backups",
                name);
        }

        private string BuildPath(string id)
        {
            return Path.Combine(this.folderPath, id + this.extension);
        }
    }
}