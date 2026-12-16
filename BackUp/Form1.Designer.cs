namespace Backup
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.txtData = new System.Windows.Forms.TextBox();
            this.BtnLoadFile = new System.Windows.Forms.Button();
            this.clbDestinations = new System.Windows.Forms.CheckedListBox();
            this.BtnBackup = new System.Windows.Forms.Button();
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.colDestination = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMessage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmbDestinations = new System.Windows.Forms.ComboBox();
            this.txtRestoreId = new System.Windows.Forms.TextBox();
            this.BtnRestore = new System.Windows.Forms.Button();
            this.txtRestoredData = new System.Windows.Forms.TextBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.lblData = new System.Windows.Forms.Label();
            this.lblDestinations = new System.Windows.Forms.Label();
            this.lblResults = new System.Windows.Forms.Label();
            this.lblRestoreDest = new System.Windows.Forms.Label();
            this.lblRestoreId = new System.Windows.Forms.Label();
            this.lblRestoredData = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.SuspendLayout();
            // 
            // txtData
            // 
            this.txtData.Location = new System.Drawing.Point(12, 30);
            this.txtData.Multiline = true;
            this.txtData.Name = "txtData";
            this.txtData.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtData.Size = new System.Drawing.Size(560, 90);
            this.txtData.TabIndex = 1;
            // 
            // BtnLoadFile
            // 
            this.BtnLoadFile.Location = new System.Drawing.Point(12, 130);
            this.BtnLoadFile.Name = "BtnLoadFile";
            this.BtnLoadFile.Size = new System.Drawing.Size(120, 28);
            this.BtnLoadFile.TabIndex = 2;
            this.BtnLoadFile.Text = "Загрузить файл";
            this.BtnLoadFile.UseVisualStyleBackColor = true;
            this.BtnLoadFile.Click += new System.EventHandler(this.BtnLoadFile_Click);
            // 
            // clbDestinations
            // 
            this.clbDestinations.CheckOnClick = true;
            this.clbDestinations.FormattingEnabled = true;
            this.clbDestinations.Location = new System.Drawing.Point(12, 190);
            this.clbDestinations.Name = "clbDestinations";
            this.clbDestinations.Size = new System.Drawing.Size(220, 94);
            this.clbDestinations.TabIndex = 3;
            this.clbDestinations.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbDestinations_ItemCheck);
            // 
            // BtnBackup
            // 
            this.BtnBackup.Location = new System.Drawing.Point(250, 220);
            this.BtnBackup.Name = "BtnBackup";
            this.BtnBackup.Size = new System.Drawing.Size(180, 36);
            this.BtnBackup.TabIndex = 4;
            this.BtnBackup.Text = "Выполнить резервное копирование";
            this.BtnBackup.UseVisualStyleBackColor = true;
            this.BtnBackup.Click += new System.EventHandler(this.BtnBackup_Click);
            // 
            // dgvResults
            // 
            this.dgvResults.AllowUserToAddRows = false;
            this.dgvResults.AllowUserToDeleteRows = false;
            this.dgvResults.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDestination,
            this.colId,
            this.colMessage});
            this.dgvResults.Location = new System.Drawing.Point(12, 310);
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.ReadOnly = true;
            this.dgvResults.Size = new System.Drawing.Size(560, 150);
            this.dgvResults.TabIndex = 5;
            // 
            // colDestination
            // 
            this.colDestination.HeaderText = "Хранилище";
            this.colDestination.Name = "colDestination";
            this.colDestination.ReadOnly = true;
            this.colDestination.Width = 160;
            // 
            // colId
            // 
            this.colId.HeaderText = "Id / статус";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.Width = 200;
            // 
            // colMessage
            // 
            this.colMessage.HeaderText = "Сообщение";
            this.colMessage.Name = "colMessage";
            this.colMessage.ReadOnly = true;
            this.colMessage.Width = 180;
            // 
            // cmbDestinations
            // 
            this.cmbDestinations.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDestinations.FormattingEnabled = true;
            this.cmbDestinations.Location = new System.Drawing.Point(80, 500);
            this.cmbDestinations.Name = "cmbDestinations";
            this.cmbDestinations.Size = new System.Drawing.Size(180, 21);
            this.cmbDestinations.TabIndex = 7;
            // 
            // txtRestoreId
            // 
            this.txtRestoreId.Location = new System.Drawing.Point(340, 500);
            this.txtRestoreId.Name = "txtRestoreId";
            this.txtRestoreId.Size = new System.Drawing.Size(230, 20);
            this.txtRestoreId.TabIndex = 9;
            // 
            // BtnRestore
            // 
            this.BtnRestore.Location = new System.Drawing.Point(580, 495);
            this.BtnRestore.Name = "BtnRestore";
            this.BtnRestore.Size = new System.Drawing.Size(100, 28);
            this.BtnRestore.TabIndex = 10;
            this.BtnRestore.Text = "Восстановить";
            this.BtnRestore.UseVisualStyleBackColor = true;
            this.BtnRestore.Click += new System.EventHandler(this.BtnRestore_Click);
            // 
            // txtRestoredData
            // 
            this.txtRestoredData.Location = new System.Drawing.Point(12, 555);
            this.txtRestoredData.Multiline = true;
            this.txtRestoredData.Name = "txtRestoredData";
            this.txtRestoredData.ReadOnly = true;
            this.txtRestoredData.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRestoredData.Size = new System.Drawing.Size(560, 90);
            this.txtRestoredData.TabIndex = 12;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // lblData
            // 
            this.lblData.AutoSize = true;
            this.lblData.Location = new System.Drawing.Point(12, 10);
            this.lblData.Name = "lblData";
            this.lblData.Size = new System.Drawing.Size(313, 13);
            this.lblData.TabIndex = 13;
            this.lblData.Text = "Данные для резервного копирования (или загрузите файл):";
            // 
            // lblDestinations
            // 
            this.lblDestinations.AutoSize = true;
            this.lblDestinations.Location = new System.Drawing.Point(12, 170);
            this.lblDestinations.Name = "lblDestinations";
            this.lblDestinations.Size = new System.Drawing.Size(313, 13);
            this.lblDestinations.TabIndex = 14;
            this.lblDestinations.Text = "Хранилища (снимите галочку, чтобы сделать недоступным):";
            // 
            // lblResults
            // 
            this.lblResults.AutoSize = true;
            this.lblResults.Location = new System.Drawing.Point(12, 290);
            this.lblResults.Name = "lblResults";
            this.lblResults.Size = new System.Drawing.Size(201, 13);
            this.lblResults.TabIndex = 15;
            this.lblResults.Text = "Результаты резервного копирования:";
            // 
            // lblRestoreDest
            // 
            this.lblRestoreDest.AutoSize = true;
            this.lblRestoreDest.Location = new System.Drawing.Point(12, 503);
            this.lblRestoreDest.Name = "lblRestoreDest";
            this.lblRestoreDest.Size = new System.Drawing.Size(68, 13);
            this.lblRestoreDest.TabIndex = 16;
            this.lblRestoreDest.Text = "Хранилище:";
            // 
            // lblRestoreId
            // 
            this.lblRestoreId.AutoSize = true;
            this.lblRestoreId.Location = new System.Drawing.Point(270, 503);
            this.lblRestoreId.Name = "lblRestoreId";
            this.lblRestoreId.Size = new System.Drawing.Size(58, 13);
            this.lblRestoreId.TabIndex = 17;
            this.lblRestoreId.Text = "Id бэкапа:";
            // 
            // lblRestoredData
            // 
            this.lblRestoredData.AutoSize = true;
            this.lblRestoredData.Location = new System.Drawing.Point(12, 535);
            this.lblRestoredData.Name = "lblRestoredData";
            this.lblRestoredData.Size = new System.Drawing.Size(143, 13);
            this.lblRestoredData.TabIndex = 0;
            this.lblRestoredData.Text = "Восстановленные данные:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 660);
            this.Controls.Add(this.lblRestoredData);
            this.Controls.Add(this.txtRestoredData);
            this.Controls.Add(this.BtnRestore);
            this.Controls.Add(this.txtRestoreId);
            this.Controls.Add(this.cmbDestinations);
            this.Controls.Add(this.dgvResults);
            this.Controls.Add(this.BtnBackup);
            this.Controls.Add(this.clbDestinations);
            this.Controls.Add(this.BtnLoadFile);
            this.Controls.Add(this.txtData);
            this.Controls.Add(this.lblData);
            this.Controls.Add(this.lblDestinations);
            this.Controls.Add(this.lblResults);
            this.Controls.Add(this.lblRestoreDest);
            this.Controls.Add(this.lblRestoreId);
            this.Name = "Form1";
            this.Text = "Система резервного копирования";
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtData;
        private System.Windows.Forms.Button BtnLoadFile;
        private System.Windows.Forms.CheckedListBox clbDestinations;
        private System.Windows.Forms.Button BtnBackup;
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDestination;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMessage;
        private System.Windows.Forms.ComboBox cmbDestinations;
        private System.Windows.Forms.TextBox txtRestoreId;
        private System.Windows.Forms.Button BtnRestore;
        private System.Windows.Forms.TextBox txtRestoredData;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Label lblData;
        private System.Windows.Forms.Label lblDestinations;
        private System.Windows.Forms.Label lblResults;
        private System.Windows.Forms.Label lblRestoreDest;
        private System.Windows.Forms.Label lblRestoreId;
        private System.Windows.Forms.Label lblRestoredData;
    }
}