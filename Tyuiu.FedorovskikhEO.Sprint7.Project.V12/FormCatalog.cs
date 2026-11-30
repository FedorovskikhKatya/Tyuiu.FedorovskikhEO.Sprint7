using Tyuiu.FedorovskikhEO.Sprint7.Project.V12.Lib;
namespace Tyuiu.FedorovskikhEO.Sprint7.Project.V12
{
    public partial class FormCatalog_FEO : Form
    {
        private List<Computer_FEO> computers_FEO = new List<Computer_FEO>();
        private DataService_FEO dataService_FEO = new DataService_FEO();

        public FormCatalog_FEO()
        {
            InitializeComponent();
            dataGridViewComputers_FEO.AutoGenerateColumns = false;
            ShowComputers_FEO();
        }
        private void ShowComputers_FEO()
        {
            dataGridViewComputers_FEO.DataSource = computers_FEO;
            labelCount_FEO.Text = "Показано " + dataGridViewComputers_FEO.Rows.Count + " из " + computers_FEO.Count;
        }
        private void MenuOpenFile_Click_FEO(object? sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialogCatalog_FEO = new OpenFileDialog())
            {
                openFileDialogCatalog_FEO.Title = "Открыть каталог компьютеров";
                openFileDialogCatalog_FEO.Filter = "Файлы CSV (*.csv)|*.csv|Все файлы (*.*)|*.*";
                if (openFileDialogCatalog_FEO.ShowDialog(this) == DialogResult.OK)
                {
                    OpenCatalog_FEO(openFileDialogCatalog_FEO.FileName);
                }
            }
        }

        private void OpenCatalog_FEO(string path)
        {
            try
            {
                computers_FEO = dataService_FEO.ReadComputers_FEO(path);
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Не удалось открыть файл", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ShowComputers_FEO();
            labelFileName_FEO.Text = Path.GetFileName(path);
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
