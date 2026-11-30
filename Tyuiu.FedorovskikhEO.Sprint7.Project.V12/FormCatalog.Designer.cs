namespace Tyuiu.FedorovskikhEO.Sprint7.Project.V12
{
    partial class FormCatalog_FEO
    {
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            menuCatalog_FEO = new MenuStrip();
            menuFile_FEO = new ToolStripMenuItem();
            menuOpenFile_FEO = new ToolStripMenuItem();
            menuExit_FEO = new ToolStripMenuItem();
            dataGridViewComputers_FEO = new DataGridView();
            columnManufacturer_FEO = new DataGridViewTextBoxColumn();
            columnModel_FEO = new DataGridViewTextBoxColumn();
            columnProcessor_FEO = new DataGridViewTextBoxColumn();
            columnFrequencyGHz_FEO = new DataGridViewTextBoxColumn();
            columnRamGB_FEO = new DataGridViewTextBoxColumn();
            columnDiskGB_FEO = new DataGridViewTextBoxColumn();
            columnReleaseDate_FEO = new DataGridViewTextBoxColumn();
            columnSeller_FEO = new DataGridViewTextBoxColumn();
            columnAddress_FEO = new DataGridViewTextBoxColumn();
            columnPhone_FEO = new DataGridViewTextBoxColumn();
            columnNotes_FEO = new DataGridViewTextBoxColumn();
            statusCatalog_FEO = new StatusStrip();
            labelCount_FEO = new ToolStripStatusLabel();
            labelFileName_FEO = new ToolStripStatusLabel();
            menuCatalog_FEO.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewComputers_FEO).BeginInit();
            statusCatalog_FEO.SuspendLayout();
            SuspendLayout();
            // 
            // menuCatalog_FEO
            // 
            menuCatalog_FEO.ImageScalingSize = new Size(20, 20);
            menuCatalog_FEO.Items.AddRange(new ToolStripItem[] { menuFile_FEO });
            menuCatalog_FEO.Location = new Point(0, 0);
            menuCatalog_FEO.Name = "menuCatalog_FEO";
            menuCatalog_FEO.Padding = new Padding(7, 3, 0, 3);
            menuCatalog_FEO.Size = new Size(1280, 30);
            menuCatalog_FEO.TabIndex = 2;
            // 
            // menuFile_FEO
            // 
            menuFile_FEO.DropDownItems.AddRange(new ToolStripItem[] { menuOpenFile_FEO, menuExit_FEO });
            menuFile_FEO.Name = "menuFile_FEO";
            menuFile_FEO.Size = new Size(59, 24);
            menuFile_FEO.Text = "Файл";
            // 
            // menuOpenFile_FEO
            // 
            menuOpenFile_FEO.Name = "menuOpenFile_FEO";
            menuOpenFile_FEO.ShortcutKeys = Keys.Control | Keys.O;
            menuOpenFile_FEO.Size = new Size(244, 26);
            menuOpenFile_FEO.Text = "Открыть CSV…";
            menuOpenFile_FEO.Click += MenuOpenFile_Click_FEO;
            // 
            // menuExit_FEO
            // 
            menuExit_FEO.Name = "menuExit_FEO";
            menuExit_FEO.Size = new Size(244, 26);
            menuExit_FEO.Text = "Выход";
            menuExit_FEO.Click += MenuExit_Click_FEO;
            // 
            // dataGridViewComputers_FEO
            // 
            dataGridViewComputers_FEO.AccessibleName = "Каталог персональных ЭВМ";
            dataGridViewComputers_FEO.AllowUserToAddRows = false;
            dataGridViewComputers_FEO.AllowUserToDeleteRows = false;
            dataGridViewComputers_FEO.AllowUserToOrderColumns = true;
            dataGridViewComputers_FEO.AllowUserToResizeRows = false;
            dataGridViewComputers_FEO.BackgroundColor = SystemColors.Window;
            dataGridViewComputers_FEO.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewComputers_FEO.Columns.AddRange(new DataGridViewColumn[] { columnManufacturer_FEO, columnModel_FEO, columnProcessor_FEO, columnFrequencyGHz_FEO, columnRamGB_FEO, columnDiskGB_FEO, columnReleaseDate_FEO, columnSeller_FEO, columnAddress_FEO, columnPhone_FEO, columnNotes_FEO });
            dataGridViewComputers_FEO.Dock = DockStyle.Fill;
            dataGridViewComputers_FEO.Location = new Point(0, 30);
            dataGridViewComputers_FEO.Margin = new Padding(3, 4, 3, 4);
            dataGridViewComputers_FEO.MultiSelect = false;
            dataGridViewComputers_FEO.Name = "dataGridViewComputers_FEO";
            dataGridViewComputers_FEO.ReadOnly = true;
            dataGridViewComputers_FEO.RowHeadersVisible = false;
            dataGridViewComputers_FEO.RowHeadersWidth = 51;
            dataGridViewComputers_FEO.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewComputers_FEO.Size = new Size(1280, 771);
            dataGridViewComputers_FEO.TabIndex = 0;
            dataGridViewComputers_FEO.CellContentClick += dataGridViewComputers_FEO_CellContentClick;
            // 
            // columnManufacturer_FEO
            // 
            columnManufacturer_FEO.DataPropertyName = "Manufacturer";
            columnManufacturer_FEO.HeaderText = "Производитель";
            columnManufacturer_FEO.MinimumWidth = 6;
            columnManufacturer_FEO.Name = "columnManufacturer_FEO";
            columnManufacturer_FEO.ReadOnly = true;
            columnManufacturer_FEO.Width = 145;
            // 
            // columnModel_FEO
            // 
            columnModel_FEO.DataPropertyName = "Model";
            columnModel_FEO.HeaderText = "Модель";
            columnModel_FEO.MinimumWidth = 6;
            columnModel_FEO.Name = "columnModel_FEO";
            columnModel_FEO.ReadOnly = true;
            columnModel_FEO.Width = 140;
            // 
            // columnProcessor_FEO
            // 
            columnProcessor_FEO.DataPropertyName = "Processor";
            columnProcessor_FEO.HeaderText = "Процессор";
            columnProcessor_FEO.MinimumWidth = 6;
            columnProcessor_FEO.Name = "columnProcessor_FEO";
            columnProcessor_FEO.ReadOnly = true;
            columnProcessor_FEO.Width = 165;
            // 
            // columnFrequencyGHz_FEO
            // 
            columnFrequencyGHz_FEO.DataPropertyName = "FrequencyGHz";
            columnFrequencyGHz_FEO.HeaderText = "Частота, ГГц";
            columnFrequencyGHz_FEO.MinimumWidth = 6;
            columnFrequencyGHz_FEO.Name = "columnFrequencyGHz_FEO";
            columnFrequencyGHz_FEO.ReadOnly = true;
            columnFrequencyGHz_FEO.Width = 110;
            // 
            // columnRamGB_FEO
            // 
            columnRamGB_FEO.DataPropertyName = "RamGB";
            columnRamGB_FEO.HeaderText = "ОЗУ, ГБ";
            columnRamGB_FEO.MinimumWidth = 6;
            columnRamGB_FEO.Name = "columnRamGB_FEO";
            columnRamGB_FEO.ReadOnly = true;
            columnRamGB_FEO.Width = 82;
            // 
            // columnDiskGB_FEO
            // 
            columnDiskGB_FEO.DataPropertyName = "DiskGB";
            columnDiskGB_FEO.HeaderText = "Диск, ГБ";
            columnDiskGB_FEO.MinimumWidth = 6;
            columnDiskGB_FEO.Name = "columnDiskGB_FEO";
            columnDiskGB_FEO.ReadOnly = true;
            columnDiskGB_FEO.Width = 92;
            // 
            // columnReleaseDate_FEO
            // 
            columnReleaseDate_FEO.DataPropertyName = "ReleaseDate";
            dataGridViewCellStyle1.Format = "dd.MM.yyyy";
            columnReleaseDate_FEO.DefaultCellStyle = dataGridViewCellStyle1;
            columnReleaseDate_FEO.HeaderText = "Дата выпуска";
            columnReleaseDate_FEO.MinimumWidth = 6;
            columnReleaseDate_FEO.Name = "columnReleaseDate_FEO";
            columnReleaseDate_FEO.ReadOnly = true;
            columnReleaseDate_FEO.Width = 130;
            // 
            // columnSeller_FEO
            // 
            columnSeller_FEO.DataPropertyName = "Seller";
            columnSeller_FEO.HeaderText = "Продавец";
            columnSeller_FEO.MinimumWidth = 6;
            columnSeller_FEO.Name = "columnSeller_FEO";
            columnSeller_FEO.ReadOnly = true;
            columnSeller_FEO.Width = 150;
            // 
            // columnAddress_FEO
            // 
            columnAddress_FEO.DataPropertyName = "Address";
            columnAddress_FEO.HeaderText = "Адрес продавца";
            columnAddress_FEO.MinimumWidth = 6;
            columnAddress_FEO.Name = "columnAddress_FEO";
            columnAddress_FEO.ReadOnly = true;
            columnAddress_FEO.Width = 185;
            // 
            // columnPhone_FEO
            // 
            columnPhone_FEO.DataPropertyName = "Phone";
            columnPhone_FEO.HeaderText = "Телефон";
            columnPhone_FEO.MinimumWidth = 6;
            columnPhone_FEO.Name = "columnPhone_FEO";
            columnPhone_FEO.ReadOnly = true;
            columnPhone_FEO.Width = 155;
            // 
            // columnNotes_FEO
            // 
            columnNotes_FEO.DataPropertyName = "Notes";
            columnNotes_FEO.HeaderText = "Примечание";
            columnNotes_FEO.MinimumWidth = 6;
            columnNotes_FEO.Name = "columnNotes_FEO";
            columnNotes_FEO.ReadOnly = true;
            columnNotes_FEO.Width = 230;
            // 
            // statusCatalog_FEO
            // 
            statusCatalog_FEO.ImageScalingSize = new Size(20, 20);
            statusCatalog_FEO.Items.AddRange(new ToolStripItem[] { labelCount_FEO, labelFileName_FEO });
            statusCatalog_FEO.Location = new Point(0, 801);
            statusCatalog_FEO.Name = "statusCatalog_FEO";
            statusCatalog_FEO.Padding = new Padding(1, 0, 16, 0);
            statusCatalog_FEO.Size = new Size(1280, 26);
            statusCatalog_FEO.TabIndex = 1;
            // 
            // labelCount_FEO
            // 
            labelCount_FEO.Name = "labelCount_FEO";
            labelCount_FEO.Size = new Size(0, 20);
            // 
            // labelFileName_FEO
            // 
            labelFileName_FEO.Name = "labelFileName_FEO";
            labelFileName_FEO.Size = new Size(118, 20);
            labelFileName_FEO.Text = "Файл не открыт";
            // 
            // FormCatalog_FEO
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 827);
            Controls.Add(dataGridViewComputers_FEO);
            Controls.Add(statusCatalog_FEO);
            Controls.Add(menuCatalog_FEO);
            MainMenuStrip = menuCatalog_FEO;
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(729, 571);
            Name = "FormCatalog_FEO";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Каталог персональных ЭВМ";
            Load += FormCatalog_FEO_Load;
            menuCatalog_FEO.ResumeLayout(false);
            menuCatalog_FEO.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewComputers_FEO).EndInit();
            statusCatalog_FEO.ResumeLayout(false);
            statusCatalog_FEO.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip menuCatalog_FEO;
        private ToolStripMenuItem menuFile_FEO;
        private ToolStripMenuItem menuOpenFile_FEO;
        private ToolStripMenuItem menuExit_FEO;
        private DataGridView dataGridViewComputers_FEO;
        private DataGridViewTextBoxColumn columnManufacturer_FEO;
        private DataGridViewTextBoxColumn columnModel_FEO;
        private DataGridViewTextBoxColumn columnProcessor_FEO;
        private DataGridViewTextBoxColumn columnFrequencyGHz_FEO;
        private DataGridViewTextBoxColumn columnRamGB_FEO;
        private DataGridViewTextBoxColumn columnDiskGB_FEO;
        private DataGridViewTextBoxColumn columnReleaseDate_FEO;
        private DataGridViewTextBoxColumn columnSeller_FEO;
        private DataGridViewTextBoxColumn columnAddress_FEO;
        private DataGridViewTextBoxColumn columnPhone_FEO;
        private DataGridViewTextBoxColumn columnNotes_FEO;
        private StatusStrip statusCatalog_FEO;
        private ToolStripStatusLabel labelCount_FEO;
        private ToolStripStatusLabel labelFileName_FEO;
    }
}
