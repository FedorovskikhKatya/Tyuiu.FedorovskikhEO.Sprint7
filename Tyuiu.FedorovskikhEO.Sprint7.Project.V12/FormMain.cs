using Tyuiu.FedorovskikhEO.Sprint7.Project.V12.Lib;

namespace Tyuiu.FedorovskikhEO.Sprint7.Project.V12
{
    public partial class FormMain_FEO : Form
    {
        private DataService_FEO dataService_FEO = new DataService_FEO();
        private CatalogQuery_FEO catalogQuery_FEO = new CatalogQuery_FEO();
        private List<string[]> catalogRows_FEO = new List<string[]>();
        private bool updatingFilters_FEO;
        private string filePath_FEO = "";
        private bool hasChanges_FEO;

        public FormMain_FEO()
        {
            InitializeComponent();
            comboBoxSort_FEO.Items.Add("Исходный порядок");
            comboBoxSort_FEO.Items.Add("Модель (А–Я)");
            comboBoxSort_FEO.Items.Add("ОЗУ по возрастанию");
            comboBoxSort_FEO.Items.Add("Частота по убыванию");
            UpdateManufacturers_FEO();
            ResetFilters_FEO();
        }

        private void UpdateCount_FEO()
        {
            int count = dataGridViewComputers_FEO.Rows.Count;
            labelCount_FEO.Text = "Показано " + count + " из " + catalogRows_FEO.Count;
            buttonEditComputer_FEO.Enabled = count > 0;
        }

        private void ButtonAddComputer_Click_FEO(object? sender, EventArgs e)
        {
            dataGridViewComputers_FEO.EndEdit();
            ResetFilters_FEO();
            string[] fields = new string[dataGridViewComputers_FEO.Columns.Count];
            for (int i = 0; i < fields.Length; i++)
                fields[i] = "";
            catalogRows_FEO.Add(fields);
            int row = dataGridViewComputers_FEO.Rows.Add(fields);
            dataGridViewComputers_FEO.Rows[row].Tag = fields;
            dataGridViewComputers_FEO.CurrentCell = dataGridViewComputers_FEO.Rows[row].Cells[0];
            dataGridViewComputers_FEO.Focus();
            dataGridViewComputers_FEO.BeginEdit(true);
            UpdateCount_FEO();
        }

        private void ButtonEditComputer_Click_FEO(object? sender, EventArgs e)
        {
            dataGridViewComputers_FEO.Focus();
            dataGridViewComputers_FEO.BeginEdit(true);
        }

        private void GridValueChanged_FEO(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                dataGridViewComputers_FEO.Rows[e.RowIndex].Tag is string[] fields)
            {
                fields[e.ColumnIndex] = $"{dataGridViewComputers_FEO.Rows[e.RowIndex].Cells[e.ColumnIndex].Value}";
                hasChanges_FEO = true;
                Text = "Каталог персональных ЭВМ *";
            }
        }

        private void UpdateManufacturers_FEO()
        {
            string selected = "";
            if (comboBoxManufacturer_FEO.SelectedIndex > 0)
                selected = comboBoxManufacturer_FEO.Text;
            updatingFilters_FEO = true;
            comboBoxManufacturer_FEO.Items.Clear();
            comboBoxManufacturer_FEO.Items.Add("Все производители");
            foreach (string[] fields in catalogRows_FEO)
            {
                string name = fields[0];
                if (name != "" && comboBoxManufacturer_FEO.FindStringExact(name, 0) <= 0)
                    comboBoxManufacturer_FEO.Items.Add(name);
            }
            int index = comboBoxManufacturer_FEO.FindStringExact(selected, 0);
            comboBoxManufacturer_FEO.SelectedIndex = Math.Max(0, index);
            updatingFilters_FEO = false;
        }

        private List<string[]> GetVisibleRows_FEO()
        {
            string manufacturer = "";
            if (comboBoxManufacturer_FEO.SelectedIndex > 0)
                manufacturer = comboBoxManufacturer_FEO.Text;
            return catalogQuery_FEO.SelectRows_FEO(catalogRows_FEO,
                textBoxSearch_FEO.Text, manufacturer, comboBoxSort_FEO.SelectedIndex);
        }

        private void ApplyFilters_FEO()
        {
            object? selectedRecord = dataGridViewComputers_FEO.CurrentRow?.Tag;
            int column = dataGridViewComputers_FEO.CurrentCellAddress.X;
            dataGridViewComputers_FEO.Rows.Clear();
            foreach (string[] fields in GetVisibleRows_FEO())
            {
                int row = dataGridViewComputers_FEO.Rows.Add(fields);
                dataGridViewComputers_FEO.Rows[row].Tag = fields;
                if (fields == selectedRecord && column >= 0)
                    dataGridViewComputers_FEO.CurrentCell = dataGridViewComputers_FEO.Rows[row].Cells[column];
            }
            UpdateCount_FEO();
        }

        private void FilterChanged_FEO(object? sender, EventArgs e)
        {
            if (!updatingFilters_FEO)
            {
                dataGridViewComputers_FEO.EndEdit();
                ApplyFilters_FEO();
            }
        }

        private void GridLeave_FEO(object? sender, EventArgs e)
        {
            dataGridViewComputers_FEO.EndEdit();
            if (hasChanges_FEO)
            {
                UpdateManufacturers_FEO();
                ApplyFilters_FEO();
            }
        }

        private void ResetFilters_FEO()
        {
            updatingFilters_FEO = true;
            textBoxSearch_FEO.Clear();
            comboBoxManufacturer_FEO.SelectedIndex = 0;
            comboBoxSort_FEO.SelectedIndex = 0;
            updatingFilters_FEO = false;
            ApplyFilters_FEO();
        }

        private void ButtonResetFilter_Click_FEO(object? sender, EventArgs e)
        {
            ResetFilters_FEO();
        }

        private void ShowStatistics_Click_FEO(object? sender, EventArgs e)
        {
            dataGridViewComputers_FEO.EndEdit();
            using (FormStatistics_FEO formStatistics_FEO = new FormStatistics_FEO())
            {
                formStatistics_FEO.ShowRows_FEO(GetVisibleRows_FEO());
                formStatistics_FEO.ShowDialog(this);
            }
        }

        private void MenuOpenFile_Click_FEO(object? sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialogCatalog_FEO = new OpenFileDialog())
            {
                openFileDialogCatalog_FEO.Title = "Открыть каталог компьютеров";
                openFileDialogCatalog_FEO.Filter = "Файлы CSV (*.csv)|*.csv|Все файлы (*.*)|*.*";
                if (openFileDialogCatalog_FEO.ShowDialog(this) == DialogResult.OK)
                    OpenCatalog_FEO(openFileDialogCatalog_FEO.FileName);
            }
        }

        private void OpenCatalog_FEO(string path)
        {
            if (!ConfirmChanges_FEO())
                return;

            List<Computer_FEO> computers;
            try
            {
                computers = dataService_FEO.ReadComputers_FEO(path);
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Не удалось открыть файл");
                return;
            }

            ShowComputers_FEO(computers, true);
            SetFile_FEO(path);
        }

        private void ShowComputers_FEO(List<Computer_FEO> computers, bool resetFilters)
        {
            catalogRows_FEO.Clear();
            foreach (Computer_FEO computer in computers)
            {
                string[] fields = { computer.Manufacturer, computer.Model, computer.Processor,
                    computer.FrequencyGHz.ToString(), computer.RamGB.ToString(), computer.DiskGB.ToString(),
                    computer.ReleaseDate.ToString("dd.MM.yyyy"), computer.Seller, computer.Address,
                    computer.Phone, computer.Notes };
                catalogRows_FEO.Add(fields);
            }
            UpdateManufacturers_FEO();
            if (resetFilters)
                ResetFilters_FEO();
            else
                ApplyFilters_FEO();
        }

        private void ButtonSaveCatalog_Click_FEO(object? sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialogCatalog_FEO = new SaveFileDialog())
            {
                saveFileDialogCatalog_FEO.Filter = "Файлы CSV (*.csv)|*.csv";
                saveFileDialogCatalog_FEO.DefaultExt = "csv";
                saveFileDialogCatalog_FEO.FileName = Path.GetFileName(filePath_FEO);
                if (filePath_FEO != "")
                    saveFileDialogCatalog_FEO.InitialDirectory = Path.GetDirectoryName(filePath_FEO);
                if (saveFileDialogCatalog_FEO.ShowDialog(this) == DialogResult.OK)
                    WriteCatalog_FEO(saveFileDialogCatalog_FEO.FileName);
            }
        }

        private void WriteCatalog_FEO(string path)
        {
            dataGridViewComputers_FEO.EndEdit();
            List<Computer_FEO> computers = new List<Computer_FEO>();
            for (int row = 0; row < catalogRows_FEO.Count; row++)
            {
                if (string.Join("", catalogRows_FEO[row]) == "")
                    continue;
                string[] fields = new string[catalogRows_FEO[row].Length];
                for (int i = 0; i < fields.Length; i++)
                {
                    fields[i] = catalogRows_FEO[row][i];
                }

                fields[3] = fields[3].Replace(',', '.');
                try
                {
                    computers.Add(dataService_FEO.CreateComputer_FEO(fields, "dd.MM.yyyy"));
                }
                catch (Exception)
                {
                    MessageBox.Show(this, "Строка каталога " + (row + 1) +
                        ". Проверьте частоту, объёмы памяти и дату выпуска (ДД.ММ.ГГГГ).", "Проверка данных");
                    return;
                }
            }

            try
            {
                dataService_FEO.WriteComputers_FEO(path, computers);
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Не удалось сохранить файл");
                return;
            }
            ShowComputers_FEO(computers, false);
            SetFile_FEO(path);
        }

        private void SetFile_FEO(string path)
        {
            filePath_FEO = path;
            labelFileName_FEO.Text = Path.GetFileName(path);
            hasChanges_FEO = false;
            Text = "Каталог персональных ЭВМ";
        }

        private bool ConfirmChanges_FEO()
        {
            dataGridViewComputers_FEO.EndEdit();
            if (!hasChanges_FEO)
                return true;
            return MessageBox.Show(this, "Продолжить без сохранения изменений?", "Каталог персональных ЭВМ",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private void FormMain_Closing_FEO(object? sender, FormClosingEventArgs e)
        {
            e.Cancel = !ConfirmChanges_FEO();
        }

        private void FormMain_KeyDown_FEO(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                e.SuppressKeyPress = true;
                buttonSaveCatalog_FEO.PerformClick();
            }
            if (e.Control && e.KeyCode == Keys.I)
            {
                e.SuppressKeyPress = true;
                buttonShowStatistics_FEO.Focus();
                buttonShowStatistics_FEO.PerformClick();
            }
        }

        private void MenuExit_Click_FEO(object? sender, EventArgs e)
        {
            Close();
        }

        private void MenuUserGuide_Click_FEO(object? sender, EventArgs e)
        {
            using (FormUserGuide_FEO formUserGuide_FEO = new FormUserGuide_FEO())
            {
                formUserGuide_FEO.ShowDialog(this);
            }
        }

        private void MenuAbout_Click_FEO(object? sender, EventArgs e)
        {
            using (FormAbout_FEO formAbout_FEO = new FormAbout_FEO())
            {
                formAbout_FEO.ShowDialog(this);
            }
        }

        private void FormMain_FEO_Load(object sender, EventArgs e)
        {

        }

        private void panelActions_FEO_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
