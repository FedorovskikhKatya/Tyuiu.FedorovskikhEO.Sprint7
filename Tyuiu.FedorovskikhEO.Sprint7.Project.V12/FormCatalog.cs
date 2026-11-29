using Tyuiu.FedorovskikhEO.Sprint7.Project.V12.Lib;

namespace Tyuiu.FedorovskikhEO.Sprint7.Project.V12
{
    public partial class FormCatalog_FEO : Form
    {
        private List<Computer_FEO> computers_FEO = new List<Computer_FEO>();

        public FormCatalog_FEO()
        {
            InitializeComponent();
            dataGridViewComputers_FEO.AutoGenerateColumns = false;
            dataGridViewComputers_FEO.DataSource = computers_FEO;
            labelCount_FEO.Text = "Показано " + dataGridViewComputers_FEO.Rows.Count + " из " + computers_FEO.Count;
        }

        private void MenuExit_Click_FEO(object? sender, EventArgs e)
        {
            Close();
        }


        private void FormCatalog_FEO_Load(object sender, EventArgs e)
        {

        }

        private void dataGridViewComputers_FEO_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
