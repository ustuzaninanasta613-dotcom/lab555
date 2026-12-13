using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Newtonsoft.Json;
using Serilog;

namespace BackupSystem
{    public partial class Form1 : Form
    {
        private BackupManager _backupManager;

        private List<IBackupDestination> _destinations;

        public Form1()
        {
            InitializeComponent();

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Console()
                .WriteTo.File("logs/app.log")
                .WriteTo.Sink(new TextBoxSink(txtLog))
                .CreateLogger();

            FormClosed += (s, e) => Log.CloseAndFlush();

            BuildBackupManager();
            SetupResultsGrid();
            FillDestinationsList();

            Log.Information("Приложение запущено");
        }

        private void BuildBackupManager()
        {
            _destinations = new List<IBackupDestination>
            {
                new LocalBackup(),
                new S3Backup(),
                new FtpBackup(),
                new NetworkFolderBackup() 
            };

            _backupManager = new BackupManager(_destinations);
        }

        private void SetupResultsGrid()
        {
            dgvResults.Rows.Clear();
        }

        private void FillDestinationsList()
        {
            clbDestinations.Items.Clear();
            foreach (var dest in _destinations)
                clbDestinations.Items.Add(dest.Name, true);

            cmbDestinations.Items.Clear();
            foreach (var dest in _destinations)
                cmbDestinations.Items.Add(dest.Name);
            if (cmbDestinations.Items.Count > 0)
                cmbDestinations.SelectedIndex = 0;
        }


        private void btnLoadFile_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                txtData.Text = System.IO.File.ReadAllText(openFileDialog1.FileName);
            }
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtData.Text))
            {
                MessageBox.Show("Введите данные или загрузите файл для резервного копирования.",
                    "Нет данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<BackupResult> results = _backupManager.BackupToAll(txtData.Text);

            dgvResults.Rows.Clear();
            foreach (var result in results)
            {
                dgvResults.Rows.Add(
                    result.DestinationName,
                    result.Success ? result.Id : "-",
                    result.Message);
                File.WriteAllText("backup_results.json",
                JsonConvert.SerializeObject(results, Formatting.Indented));
                File.WriteAllText("destinations.json",
                JsonConvert.SerializeObject(_destinations, Formatting.Indented));
                Log.Information("Результаты сохранены в backup_results.json и destinations.json");
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (cmbDestinations.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите хранилище для восстановления.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtRestoreId.Text))
            {
                MessageBox.Show("Введите идентификатор бэкапа (id), полученный при сохранении.");
                return;
            }

            IBackupDestination selected = _destinations[cmbDestinations.SelectedIndex];

            try
            {
                string restored = _backupManager.RestoreFrom(selected, txtRestoreId.Text.Trim());
                txtRestoredData.Text = restored;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Не удалось восстановить данные из {Destination}", selected.Name);
                MessageBox.Show("Не удалось восстановить данные: " + ex.Message,
                    "Ошибка восстановления", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clbDestinations_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            bool willBeAvailable = e.NewValue == CheckState.Checked;

            _destinations[e.Index].ForceUnavailable = !willBeAvailable;

            Log.Information("Хранилище {Destination}: {State}",
                _destinations[e.Index].Name, willBeAvailable ? "доступно" : "отключено");
        }
    }
}