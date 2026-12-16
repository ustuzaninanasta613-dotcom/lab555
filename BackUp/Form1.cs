// <copyright file="Form1.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Backup
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Windows.Forms;
    using Serilog;

    /// <summary>
    /// Главная форма приложения резервного копирования.
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly List<IBackupDestination> destinations;
        private readonly BackupManager backupManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="Form1"/> class.
        /// </summary>
        public Form1()
        {
            this.InitializeComponent();

            LoggerConfig.Initialize();
            Log.Information("Приложение запущено. Главная форма загружена.");

            this.destinations = CreateDestinations();
            this.backupManager = new BackupManager(this.destinations);

            this.SetupResultsGrid();
            this.FillDestinationsList();

            this.FormClosed += (sender, e) => Log.CloseAndFlush();
        }

        private static List<IBackupDestination> CreateDestinations()
        {
            return new List<IBackupDestination>
            {
                new LocalBackup(),
                new S3Backup(),
                new FtpBackup(),
                new NetworkFolderBackup(), // добавлен без изменения BackupManager
            };
        }

        private void SetupResultsGrid()
        {
            this.dgvResults.Rows.Clear();
        }

        private void FillDestinationsList()
        {
            this.clbDestinations.Items.Clear();
            this.cmbDestinations.Items.Clear();

            foreach (IBackupDestination destination in this.destinations)
            {
                this.clbDestinations.Items.Add(destination.Name, true);
                this.cmbDestinations.Items.Add(destination.Name);
            }

            if (this.cmbDestinations.Items.Count > 0)
            {
                this.cmbDestinations.SelectedIndex = 0;
            }

            Log.Debug("Список хранилищ заполнен: {Count}", this.destinations.Count);
        }

        /// <summary>
        /// Обработчик кнопки «Загрузить файл».
        /// </summary>
        private void BtnLoadFile_Click(object sender, EventArgs e)
        {
            if (this.openFileDialog1.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            string fileName = this.openFileDialog1.FileName;
            Log.Information("Загрузка файла {File}", fileName);

            try
            {
                this.txtData.Text = File.ReadAllText(fileName);
                Log.Debug("Файл загружен, символов: {Length}", this.txtData.TextLength);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Log.Error(ex, "Не удалось прочитать файл {File}", fileName);
                MessageBox.Show(
                    "Не удалось прочитать файл: " + ex.Message,
                    "Ошибка чтения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик кнопки «Резервное копирование».
        /// </summary>
        private void BtnBackup_Click(object sender, EventArgs e)
        {
            Log.Information("Пользователь нажал кнопку 'Резервное копирование'");

            if (string.IsNullOrWhiteSpace(this.txtData.Text))
            {
                Log.Warning("Попытка копирования пустых данных");
                MessageBox.Show(
                    "Введите данные или загрузите файл для резервного копирования.",
                    "Нет данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            List<BackupResult> results = this.backupManager.BackupToAll(this.txtData.Text);

            this.dgvResults.Rows.Clear();
            foreach (BackupResult result in results)
            {
                this.dgvResults.Rows.Add(
                    result.DestinationName,
                    result.Success ? result.Id : "-",
                    result.Message);
            }
        }

        /// <summary>
        /// Обработчик кнопки «Восстановить».
        /// </summary>
        private void BtnRestore_Click(object sender, EventArgs e)
        {
            Log.Information("Пользователь нажал кнопку 'Восстановить'");

            if (this.cmbDestinations.SelectedIndex < 0)
            {
                Log.Warning("Хранилище для восстановления не выбрано");
                MessageBox.Show("Выберите хранилище для восстановления.");
                return;
            }

            if (string.IsNullOrWhiteSpace(this.txtRestoreId.Text))
            {
                Log.Warning("Не введён идентификатор бэкапа");
                MessageBox.Show("Введите идентификатор бэкапа (id), полученный при сохранении.");
                return;
            }

            IBackupDestination selected = this.destinations[this.cmbDestinations.SelectedIndex];

            try
            {
                this.txtRestoredData.Text = this.backupManager.RestoreFrom(selected, this.txtRestoreId.Text.Trim());
                Log.Information("Данные восстановлены из «{Destination}»", selected.Name);
            }
            catch (Exception ex) when (ex is IOException
                || ex is ArgumentException
                || ex is InvalidOperationException)
            {
                Log.Error(ex, "Ошибка восстановления из «{Destination}»", selected.Name);
                MessageBox.Show(
                    "Не удалось восстановить данные: " + ex.Message,
                    "Ошибка восстановления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик переключения доступности хранилища.
        /// </summary>
        private void clbDestinations_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            bool willBeAvailable = e.NewValue == CheckState.Checked;
            IBackupDestination destination = this.destinations[e.Index];

            if (destination is FileBackupDestinationBase fileDestination)
            {
                fileDestination.ForceUnavailable = !willBeAvailable;
                Log.Debug("Хранилище «{Destination}»: доступно = {Available}", destination.Name, willBeAvailable);
            }
            else
            {
                Log.Warning("Хранилище «{Destination}» не поддерживает принудительное отключение", destination.Name);
            }
        }
    }
}