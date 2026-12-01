using Tyuiu.FedorovskikhEO.Sprint7.Project.V12.Lib;

namespace Tyuiu.FedorovskikhEO.Sprint7.Project.V12
{
    public partial class FormCatalog_FEO : Form
    {
        private DataService_FEO dataService_FEO = new DataService_FEO();
        private string filePath_FEO = "";
        private bool hasChanges_FEO;

        public FormCatalog_FEO()
        {
            InitializeComponent();
            UpdateCount_FEO();
        }

        private void UpdateCount_FEO()
        {
            int count = dataGridViewComputers_FEO.Rows.Count;
            labelCount_FEO.Text = "Показано " + count + " из " + count;
            buttonEditComputer_FEO.Enabled = count > 0;
        }

        private void ButtonAddComputer_Click_FEO(object? sender, EventArgs e)
        {
            int row = dataGridViewComputers_FEO.Rows.Add();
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
            if (e.RowIndex >= 0)
            {
                hasChanges_FEO = true;
                Text = "Каталог персональных ЭВМ *";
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

            ShowComputers_FEO(computers);
            SetFile_FEO(path);
        }

        private void ShowComputers_FEO(List<Computer_FEO> computers)
        {
            dataGridViewComputers_FEO.Rows.Clear();
            foreach (Computer_FEO computer in computers)
            {
                dataGridViewComputers_FEO.Rows.Add(computer.Manufacturer, computer.Model, computer.Processor,
                    computer.FrequencyGHz.ToString(), computer.RamGB.ToString(), computer.DiskGB.ToString(),
                    computer.ReleaseDate.ToString("dd.MM.yyyy"), computer.Seller, computer.Address,
                    computer.Phone, computer.Notes);
            }
            UpdateCount_FEO();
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
            foreach (DataGridViewRow row in dataGridViewComputers_FEO.Rows)
            {
                string[] fields = new string[row.Cells.Count];
                bool emptyRow = true;
                for (int i = 0; i < fields.Length; i++)
                {
                    fields[i] = $"{row.Cells[i].Value}";
                    if (fields[i] != "")
                        emptyRow = false;
                }
                if (emptyRow)
                    continue;

                fields[3] = fields[3].Replace(',', '.');
                try
                {
                    computers.Add(dataService_FEO.CreateComputer_FEO(fields, "dd.MM.yyyy"));
                }
                catch (Exception)
                {
                    MessageBox.Show(this, "Строка " + (row.Index + 1) +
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
            ShowComputers_FEO(computers);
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

        private void FormCatalog_Closing_FEO(object? sender, FormClosingEventArgs e)
        {
            e.Cancel = !ConfirmChanges_FEO();
        }

        private void FormCatalog_KeyDown_FEO(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                e.SuppressKeyPress = true;
                buttonSaveCatalog_FEO.PerformClick();
            }
        }

        private void MenuExit_Click_FEO(object? sender, EventArgs e)
        {
            Close();
        }

        private void FormCatalog_FEO_Load(object? sender, EventArgs e)
        {
        }

        private void dataGridViewComputers_FEO_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
