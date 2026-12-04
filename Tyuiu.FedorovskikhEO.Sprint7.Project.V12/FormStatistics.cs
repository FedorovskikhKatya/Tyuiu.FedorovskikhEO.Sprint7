using Tyuiu.FedorovskikhEO.Sprint7.Project.V12.Lib;

namespace Tyuiu.FedorovskikhEO.Sprint7.Project.V12
{
    public partial class FormStatistics_FEO : Form
    {
        public FormStatistics_FEO()
        {
            InitializeComponent();
        }

        public void ShowRows_FEO(List<string[]> rows)
        {
            chartManufacturers_FEO.Series[0].Points.Clear();
            chartManufacturers_FEO.Visible = false;
            CatalogStatistics_FEO statistics = new CatalogStatistics_FEO();
            for (int i = 0; i < rows.Count; i++)
            {
                string[] fields = rows[i];
                if (string.Join("", fields) == "")
                    continue;
                if (!int.TryParse(fields[4], out int ram))
                {
                    labelSummary_FEO.Text = "В строке " + (i + 1) + " введите объём ОЗУ целым числом.";
                    return;
                }
                statistics.AddComputer_FEO(fields[0], ram);
            }

            string average = "—";
            string minimum = "—";
            string maximum = "—";
            if (statistics.Count_FEO > 0)
            {
                average = statistics.AverageRam_FEO.ToString("0.##") + " ГБ";
                minimum = statistics.MinRam_FEO + " ГБ";
                maximum = statistics.MaxRam_FEO + " ГБ";
            }

            labelSummary_FEO.Text = "Компьютеров: " + statistics.Count_FEO + Environment.NewLine
                + "Сумма ОЗУ: " + statistics.TotalRam_FEO + " ГБ" + Environment.NewLine
                + "Среднее ОЗУ: " + average + Environment.NewLine
                + "Минимум ОЗУ: " + minimum + Environment.NewLine
                + "Максимум ОЗУ: " + maximum;

            if (statistics.Count_FEO == 0)
            {
                labelSummary_FEO.Text += Environment.NewLine + "В выборке нет компьютеров.";
                return;
            }

            for (int i = 0; i < statistics.Manufacturers_FEO.Count; i++)
            {
                int count = statistics.ManufacturerCounts_FEO[i];
                string manufacturer = statistics.Manufacturers_FEO[i];
                if (manufacturer == "")
                    manufacturer = "Не указан";
                chartManufacturers_FEO.Series[0].Points.AddXY(i + 1, count);
                chartManufacturers_FEO.Series[0].Points[i].AxisLabel = manufacturer;
            }
            chartManufacturers_FEO.ChartAreas[0].AxisY.Interval = 0;
            if (statistics.Count_FEO <= 10)
                chartManufacturers_FEO.ChartAreas[0].AxisY.Interval = 1;
            chartManufacturers_FEO.Visible = true;
        }

        private void chartManufacturers_FEO_Click(object sender, EventArgs e)
        {

        }

        private void buttonCloseStatistics_FEO_Click(object sender, EventArgs e)
        {

        }
    }
}
