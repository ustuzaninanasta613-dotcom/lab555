/*namespace BackupSystem
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion
    }
}*/

namespace BackupSystem
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        // --- Компоненты ---
        private System.Windows.Forms.Label lblData;
        private System.Windows.Forms.TextBox txtData;
        private System.Windows.Forms.Button btnLoadFile;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;

        private System.Windows.Forms.Label lblDestinations;
        private System.Windows.Forms.CheckedListBox clbDestinations;
        private System.Windows.Forms.Button btnBackup;

        private System.Windows.Forms.Label lblResults;
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDestination;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMessage;

        private System.Windows.Forms.GroupBox grpRestore;
        private System.Windows.Forms.Label lblDestSelect;
        private System.Windows.Forms.ComboBox cmbDestinations;
        private System.Windows.Forms.Label lblIdSelect;
        private System.Windows.Forms.TextBox txtRestoreId;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Label lblRestoredData;
        private System.Windows.Forms.TextBox txtRestoredData;

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            lblData = new Label();
            txtData = new TextBox();
            btnLoadFile = new Button();
            openFileDialog1 = new OpenFileDialog();
            lblDestinations = new Label();
            clbDestinations = new CheckedListBox();
            btnBackup = new Button();
            lblResults = new Label();
            dgvResults = new DataGridView();
            colDestination = new DataGridViewTextBoxColumn();
            colId = new DataGridViewTextBoxColumn();
            colMessage = new DataGridViewTextBoxColumn();
            grpRestore = new GroupBox();
            lblDestSelect = new Label();
            cmbDestinations = new ComboBox();
            lblIdSelect = new Label();
            txtRestoreId = new TextBox();
            btnRestore = new Button();
            lblRestoredData = new Label();
            txtRestoredData = new TextBox();
            txtLog = new TextBox();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            grpRestore.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lblData
            // 
            lblData.AutoSize = true;
            lblData.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblData.Location = new Point(14, 10);
            lblData.Margin = new Padding(4, 0, 4, 0);
            lblData.Name = "lblData";
            lblData.Size = new Size(356, 15);
            lblData.TabIndex = 0;
            lblData.Text = "Данные для резервного копирования (или загрузите файл):";
            // 
            // txtData
            // 
            txtData.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtData.BackColor = SystemColors.ButtonHighlight;
            txtData.Location = new Point(14, 32);
            txtData.Margin = new Padding(4, 3, 4, 3);
            txtData.Multiline = true;
            txtData.Name = "txtData";
            txtData.ScrollBars = ScrollBars.Vertical;
            txtData.Size = new Size(995, 64);
            txtData.TabIndex = 1;
            // 
            // btnLoadFile
            // 
            btnLoadFile.BackColor = Color.PaleVioletRed;
            btnLoadFile.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnLoadFile.Location = new Point(13, 102);
            btnLoadFile.Margin = new Padding(4, 3, 4, 3);
            btnLoadFile.Name = "btnLoadFile";
            btnLoadFile.Size = new Size(202, 30);
            btnLoadFile.TabIndex = 2;
            btnLoadFile.Text = "Загрузить файл";
            btnLoadFile.UseVisualStyleBackColor = false;
            btnLoadFile.Click += btnLoadFile_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.Title = "Выберите файл для резервного копирования";
            // 
            // lblDestinations
            // 
            lblDestinations.AutoSize = true;
            lblDestinations.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblDestinations.Location = new Point(12, 138);
            lblDestinations.Margin = new Padding(4, 0, 4, 0);
            lblDestinations.Name = "lblDestinations";
            lblDestinations.Size = new Size(357, 15);
            lblDestinations.TabIndex = 3;
            lblDestinations.Text = "Хранилища (снимите галочку, чтобы сделать недоступным):";
            // 
            // clbDestinations
            // 
            clbDestinations.BackColor = SystemColors.ButtonHighlight;
            clbDestinations.CheckOnClick = true;
            clbDestinations.FormattingEnabled = true;
            clbDestinations.Location = new Point(12, 160);
            clbDestinations.Margin = new Padding(4, 3, 4, 3);
            clbDestinations.Name = "clbDestinations";
            clbDestinations.Size = new Size(349, 100);
            clbDestinations.TabIndex = 4;
            clbDestinations.ItemCheck += clbDestinations_ItemCheck;
            // 
            // btnBackup
            // 
            btnBackup.BackColor = Color.PaleVioletRed;
            btnBackup.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnBackup.Location = new Point(383, 160);
            btnBackup.Margin = new Padding(4, 3, 4, 3);
            btnBackup.Name = "btnBackup";
            btnBackup.Size = new Size(295, 47);
            btnBackup.TabIndex = 5;
            btnBackup.Text = "Выполнить резервное копирование";
            btnBackup.UseVisualStyleBackColor = false;
            btnBackup.Click += btnBackup_Click;
            // 
            // lblResults
            // 
            lblResults.AutoSize = true;
            lblResults.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblResults.Location = new Point(12, 265);
            lblResults.Margin = new Padding(4, 0, 4, 0);
            lblResults.Name = "lblResults";
            lblResults.Size = new Size(229, 15);
            lblResults.TabIndex = 6;
            lblResults.Text = "Результаты резервного копирования:";
            // 
            // dgvResults
            // 
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AllowUserToDeleteRows = false;
            dgvResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvResults.BackgroundColor = SystemColors.ButtonHighlight;
            dgvResults.Columns.AddRange(new DataGridViewColumn[] { colDestination, colId, colMessage });
            dgvResults.Location = new Point(15, 240);
            dgvResults.Margin = new Padding(4, 3, 4, 3);
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.RowHeadersVisible = false;
            dgvResults.Size = new Size(995, 145);
            dgvResults.TabIndex = 7;
            // 
            // colDestination
            // 
            colDestination.HeaderText = "Хранилище";
            colDestination.Name = "colDestination";
            colDestination.ReadOnly = true;
            colDestination.Width = 200;
            // 
            // colId
            // 
            colId.HeaderText = "Id / статус";
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Width = 300;
            // 
            // colMessage
            // 
            colMessage.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colMessage.HeaderText = "Сообщение";
            colMessage.Name = "colMessage";
            colMessage.ReadOnly = true;
            // 
            // grpRestore
            // 
            grpRestore.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpRestore.Controls.Add(lblDestSelect);
            grpRestore.Controls.Add(cmbDestinations);
            grpRestore.Controls.Add(lblIdSelect);
            grpRestore.Controls.Add(txtRestoreId);
            grpRestore.Controls.Add(btnRestore);
            grpRestore.Controls.Add(lblRestoredData);
            grpRestore.Controls.Add(txtRestoredData);
            grpRestore.Location = new Point(12, 438);
            grpRestore.Margin = new Padding(4, 3, 4, 3);
            grpRestore.Name = "grpRestore";
            grpRestore.Padding = new Padding(4, 3, 4, 3);
            grpRestore.Size = new Size(995, 194);
            grpRestore.TabIndex = 8;
            grpRestore.TabStop = false;
            grpRestore.Text = "Восстановление";
            // 
            // lblDestSelect
            // 
            lblDestSelect.AutoSize = true;
            lblDestSelect.Location = new Point(18, 35);
            lblDestSelect.Margin = new Padding(4, 0, 4, 0);
            lblDestSelect.Name = "lblDestSelect";
            lblDestSelect.Size = new Size(76, 15);
            lblDestSelect.TabIndex = 0;
            lblDestSelect.Text = "Хранилище:";
            // 
            // cmbDestinations
            // 
            cmbDestinations.BackColor = SystemColors.ButtonHighlight;
            cmbDestinations.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDestinations.FormattingEnabled = true;
            cmbDestinations.Location = new Point(117, 31);
            cmbDestinations.Margin = new Padding(4, 3, 4, 3);
            cmbDestinations.Name = "cmbDestinations";
            cmbDestinations.Size = new Size(256, 23);
            cmbDestinations.TabIndex = 1;
            // 
            // lblIdSelect
            // 
            lblIdSelect.AutoSize = true;
            lblIdSelect.Location = new Point(397, 35);
            lblIdSelect.Margin = new Padding(4, 0, 4, 0);
            lblIdSelect.Name = "lblIdSelect";
            lblIdSelect.Size = new Size(63, 15);
            lblIdSelect.TabIndex = 2;
            lblIdSelect.Text = "Id бэкапа:";
            // 
            // txtRestoreId
            // 
            txtRestoreId.BackColor = SystemColors.ButtonHighlight;
            txtRestoreId.Location = new Point(467, 31);
            txtRestoreId.Margin = new Padding(4, 3, 4, 3);
            txtRestoreId.Name = "txtRestoreId";
            txtRestoreId.Size = new Size(303, 21);
            txtRestoreId.TabIndex = 3;
            // 
            // btnRestore
            // 
            btnRestore.BackColor = Color.PaleVioletRed;
            btnRestore.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnRestore.Location = new Point(793, 29);
            btnRestore.Margin = new Padding(4, 3, 4, 3);
            btnRestore.Name = "btnRestore";
            btnRestore.Size = new Size(179, 26);
            btnRestore.TabIndex = 4;
            btnRestore.Text = "Восстановить";
            btnRestore.UseVisualStyleBackColor = false;
            btnRestore.Click += btnRestore_Click;
            // 
            // lblRestoredData
            // 
            lblRestoredData.AutoSize = true;
            lblRestoredData.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblRestoredData.Location = new Point(18, 62);
            lblRestoredData.Margin = new Padding(4, 0, 4, 0);
            lblRestoredData.Name = "lblRestoredData";
            lblRestoredData.Size = new Size(163, 15);
            lblRestoredData.TabIndex = 5;
            lblRestoredData.Text = "Восстановленные данные:";
            // 
            // txtRestoredData
            // 
            txtRestoredData.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtRestoredData.BackColor = SystemColors.ButtonHighlight;
            txtRestoredData.Location = new Point(18, 84);
            txtRestoredData.Margin = new Padding(4, 3, 4, 3);
            txtRestoredData.Multiline = true;
            txtRestoredData.Name = "txtRestoredData";
            txtRestoredData.ReadOnly = true;
            txtRestoredData.ScrollBars = ScrollBars.Vertical;
            txtRestoredData.Size = new Size(954, 100);
            txtRestoredData.TabIndex = 6;
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.White;
            txtLog.Location = new Point(15, 20);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(954, 108);
            txtLog.TabIndex = 9;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtLog);
            groupBox1.Location = new Point(15, 637);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(994, 135);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Логирование";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(1023, 777);
            Controls.Add(grpRestore);
            Controls.Add(dgvResults);
            Controls.Add(lblResults);
            Controls.Add(btnBackup);
            Controls.Add(clbDestinations);
            Controls.Add(lblDestinations);
            Controls.Add(btnLoadFile);
            Controls.Add(txtData);
            Controls.Add(lblData);
            Controls.Add(groupBox1);
            Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            MinimumSize = new Size(814, 571);
            Name = "Form1";
            Text = "Система резервного копирования";
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            grpRestore.ResumeLayout(false);
            grpRestore.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private TextBox txtLog;
        private GroupBox groupBox1;
    }
}

