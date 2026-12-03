using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.FedorovskikhEO.Sprint7.Project.V12
{
    partial class FormStatistics_FEO
    {
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormStatistics_FEO));
            labelSummary_FEO = new Label();
            chartManufacturers_FEO = new Chart();
            ChartArea chartAreaManufacturers_FEO = new ChartArea();
            Series seriesComputers_FEO = new Series();
            buttonCloseStatistics_FEO = new Button();
            SuspendLayout();

            labelSummary_FEO.Name = "labelSummary_FEO";
            labelSummary_FEO.AutoSize = true;
            labelSummary_FEO.Location = new Point(12, 12);

            chartManufacturers_FEO.Name = "chartManufacturers_FEO";
            chartManufacturers_FEO.Location = new Point(12, 122);
            chartManufacturers_FEO.Size = new Size(636, 260);
            chartManufacturers_FEO.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartAreaManufacturers_FEO.Name = "chartAreaManufacturers_FEO";
            chartAreaManufacturers_FEO.AxisX.Title = "Производитель";
            chartAreaManufacturers_FEO.AxisX.Interval = 1;
            chartAreaManufacturers_FEO.AxisX.MajorGrid.Enabled = false;
            chartAreaManufacturers_FEO.AxisY.Title = "Количество компьютеров, шт.";
            chartAreaManufacturers_FEO.AxisY.Minimum = 0;
            chartAreaManufacturers_FEO.AxisY.MajorGrid.Enabled = false;
            chartManufacturers_FEO.ChartAreas.Add(chartAreaManufacturers_FEO);
            seriesComputers_FEO.Name = "seriesComputers_FEO";
            seriesComputers_FEO.ChartArea = "chartAreaManufacturers_FEO";
            seriesComputers_FEO.ChartType = SeriesChartType.Column;
            seriesComputers_FEO.IsValueShownAsLabel = true;
            chartManufacturers_FEO.Series.Add(seriesComputers_FEO);

            buttonCloseStatistics_FEO.Name = "buttonCloseStatistics_FEO";
            buttonCloseStatistics_FEO.Text = "Закрыть";
            buttonCloseStatistics_FEO.Image = (Image)resources.GetObject("buttonCloseStatistics_FEO.Image");
            buttonCloseStatistics_FEO.TextImageRelation = TextImageRelation.ImageBeforeText;
            buttonCloseStatistics_FEO.Location = new Point(512, 387);
            buttonCloseStatistics_FEO.Size = new Size(136, 52);
            buttonCloseStatistics_FEO.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCloseStatistics_FEO.DialogResult = DialogResult.Cancel;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(660, 450);
            MinimumSize = new Size(480, 380);
            Name = "FormStatistics_FEO";
            Text = "Статистика текущей выборки";
            StartPosition = FormStartPosition.CenterParent;
            CancelButton = buttonCloseStatistics_FEO;
            Controls.Add(labelSummary_FEO);
            Controls.Add(chartManufacturers_FEO);
            Controls.Add(buttonCloseStatistics_FEO);
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelSummary_FEO;
        private Chart chartManufacturers_FEO;
        private Button buttonCloseStatistics_FEO;
    }
}
