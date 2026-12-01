namespace Tyuiu.FedorovskikhEO.Sprint7.Project.V12
{
    partial class FormCatalog_FEO
    {
        private void InitializeComponent()
        {
            menuCatalog_FEO = new MenuStrip();
            menuFile_FEO = new ToolStripMenuItem();
            menuOpenFile_FEO = new ToolStripMenuItem();
            menuExit_FEO = new ToolStripMenuItem();
            panelActions_FEO = new Panel();
            buttonAddComputer_FEO = new Button();
            buttonEditComputer_FEO = new Button();
            buttonSaveCatalog_FEO = new Button();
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
            panelActions_FEO.SuspendLayout();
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

            panelActions_FEO.Name = "panelActions_FEO";
            panelActions_FEO.Dock = DockStyle.Top;
            panelActions_FEO.Height = 44;
            panelActions_FEO.TabIndex = 0;
            panelActions_FEO.Controls.Add(buttonAddComputer_FEO);
            panelActions_FEO.Controls.Add(buttonEditComputer_FEO);
            panelActions_FEO.Controls.Add(buttonSaveCatalog_FEO);

            buttonAddComputer_FEO.Name = "buttonAddComputer_FEO";
            buttonAddComputer_FEO.Text = "Добавить";
            buttonAddComputer_FEO.Location = new Point(8, 6);
            buttonAddComputer_FEO.Size = new Size(112, 32);
            buttonAddComputer_FEO.TabIndex = 0;
            buttonAddComputer_FEO.Click += ButtonAddComputer_Click_FEO;

            buttonEditComputer_FEO.Name = "buttonEditComputer_FEO";
            buttonEditComputer_FEO.Text = "Изменить";
            buttonEditComputer_FEO.Location = new Point(128, 6);
            buttonEditComputer_FEO.Size = new Size(112, 32);
            buttonEditComputer_FEO.TabIndex = 1;
            buttonEditComputer_FEO.Click += ButtonEditComputer_Click_FEO;

            buttonSaveCatalog_FEO.Name = "buttonSaveCatalog_FEO";
            buttonSaveCatalog_FEO.Text = "Сохранить";
            buttonSaveCatalog_FEO.Location = new Point(248, 6);
            buttonSaveCatalog_FEO.Size = new Size(112, 32);
            buttonSaveCatalog_FEO.TabIndex = 2;
            buttonSaveCatalog_FEO.Click += ButtonSaveCatalog_Click_FEO;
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
            dataGridViewComputers_FEO.Columns.Add(columnManufacturer_FEO);
            dataGridViewComputers_FEO.Columns.Add(columnModel_FEO);
            dataGridViewComputers_FEO.Columns.Add(columnProcessor_FEO);
            dataGridViewComputers_FEO.Columns.Add(columnFrequencyGHz_FEO);
            dataGridViewComputers_FEO.Columns.Add(columnRamGB_FEO);
            dataGridViewComputers_FEO.Columns.Add(columnDiskGB_FEO);
            dataGridViewComputers_FEO.Columns.Add(columnReleaseDate_FEO);
            dataGridViewComputers_FEO.Columns.Add(columnSeller_FEO);
            dataGridViewComputers_FEO.Columns.Add(columnAddress_FEO);
            dataGridViewComputers_FEO.Columns.Add(columnPhone_FEO);
            dataGridViewComputers_FEO.Columns.Add(columnNotes_FEO);
            dataGridViewComputers_FEO.Dock = DockStyle.Fill;
            dataGridViewComputers_FEO.Location = new Point(0, 74);
            dataGridViewComputers_FEO.Margin = new Padding(3, 4, 3, 4);
            dataGridViewComputers_FEO.MultiSelect = false;
            dataGridViewComputers_FEO.Name = "dataGridViewComputers_FEO";
            dataGridViewComputers_FEO.RowHeadersVisible = false;
            dataGridViewComputers_FEO.RowHeadersWidth = 51;
            dataGridViewComputers_FEO.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dataGridViewComputers_FEO.Size = new Size(1280, 727);
            dataGridViewComputers_FEO.TabIndex = 1;
            dataGridViewComputers_FEO.CellValueChanged += GridValueChanged_FEO;
            dataGridViewComputers_FEO.CellContentClick += dataGridViewComputers_FEO_CellContentClick;
            // 
            // columnManufacturer_FEO
            // 
            columnManufacturer_FEO.HeaderText = "Производитель";
            columnManufacturer_FEO.MinimumWidth = 6;
            columnManufacturer_FEO.Name = "columnManufacturer_FEO";
            columnManufacturer_FEO.Width = 145;
            // 
            // columnModel_FEO
            // 
            columnModel_FEO.HeaderText = "Модель";
            columnModel_FEO.MinimumWidth = 6;
            columnModel_FEO.Name = "columnModel_FEO";
            columnModel_FEO.Width = 140;
            // 
            // columnProcessor_FEO
            // 
            columnProcessor_FEO.HeaderText = "Процессор";
            columnProcessor_FEO.MinimumWidth = 6;
            columnProcessor_FEO.Name = "columnProcessor_FEO";
            columnProcessor_FEO.Width = 165;
            // 
            // columnFrequencyGHz_FEO
            // 
            columnFrequencyGHz_FEO.HeaderText = "Частота, ГГц";
            columnFrequencyGHz_FEO.MinimumWidth = 6;
            columnFrequencyGHz_FEO.Name = "columnFrequencyGHz_FEO";
            columnFrequencyGHz_FEO.Width = 110;
            // 
            // columnRamGB_FEO
            // 
            columnRamGB_FEO.HeaderText = "ОЗУ, ГБ";
            columnRamGB_FEO.MinimumWidth = 6;
            columnRamGB_FEO.Name = "columnRamGB_FEO";
            columnRamGB_FEO.Width = 82;
            // 
            // columnDiskGB_FEO
            // 
            columnDiskGB_FEO.HeaderText = "Диск, ГБ";
            columnDiskGB_FEO.MinimumWidth = 6;
            columnDiskGB_FEO.Name = "columnDiskGB_FEO";
            columnDiskGB_FEO.Width = 92;
            // 
            // columnReleaseDate_FEO
            // 
            columnReleaseDate_FEO.HeaderText = "Дата выпуска";
            columnReleaseDate_FEO.MinimumWidth = 6;
            columnReleaseDate_FEO.Name = "columnReleaseDate_FEO";
            columnReleaseDate_FEO.Width = 130;
            // 
            // columnSeller_FEO
            // 
            columnSeller_FEO.HeaderText = "Продавец";
            columnSeller_FEO.MinimumWidth = 6;
            columnSeller_FEO.Name = "columnSeller_FEO";
            columnSeller_FEO.Width = 150;
            // 
            // columnAddress_FEO
            // 
            columnAddress_FEO.HeaderText = "Адрес продавца";
            columnAddress_FEO.MinimumWidth = 6;
            columnAddress_FEO.Name = "columnAddress_FEO";
            columnAddress_FEO.Width = 185;
            // 
            // columnPhone_FEO
            // 
            columnPhone_FEO.HeaderText = "Телефон";
            columnPhone_FEO.MinimumWidth = 6;
            columnPhone_FEO.Name = "columnPhone_FEO";
            columnPhone_FEO.Width = 155;
            // 
            // columnNotes_FEO
            // 
            columnNotes_FEO.HeaderText = "Примечание";
            columnNotes_FEO.MinimumWidth = 6;
            columnNotes_FEO.Name = "columnNotes_FEO";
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
            Controls.Add(panelActions_FEO);
            Controls.Add(statusCatalog_FEO);
            Controls.Add(menuCatalog_FEO);
            KeyPreview = true;
            MainMenuStrip = menuCatalog_FEO;
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(729, 571);
            Name = "FormCatalog_FEO";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Каталог персональных ЭВМ";
            FormClosing += FormCatalog_Closing_FEO;
            KeyDown += FormCatalog_KeyDown_FEO;
            Load += FormCatalog_FEO_Load;
            menuCatalog_FEO.ResumeLayout(false);
            menuCatalog_FEO.PerformLayout();
            panelActions_FEO.ResumeLayout(false);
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
        private Panel panelActions_FEO;
        private Button buttonAddComputer_FEO;
        private Button buttonEditComputer_FEO;
        private Button buttonSaveCatalog_FEO;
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
