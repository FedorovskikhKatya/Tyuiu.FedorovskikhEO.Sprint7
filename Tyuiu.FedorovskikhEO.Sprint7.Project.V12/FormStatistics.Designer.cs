using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.FedorovskikhEO.Sprint7.Project.V12
{
    partial class FormStatistics_FEO
    {
        private void InitializeComponent()
        {
            ChartArea chartArea1 = new ChartArea();
            Series series1 = new Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormStatistics_FEO));
            labelSummary_FEO = new Label();
            chartManufacturers_FEO = new Chart();
            buttonCloseStatistics_FEO = new Button();
            ((System.ComponentModel.ISupportInitialize)chartManufacturers_FEO).BeginInit();
            SuspendLayout();

            labelSummary_FEO.AutoSize = true;
            labelSummary_FEO.Location = new Point(12, 12);
            labelSummary_FEO.Name = "labelSummary_FEO";
            labelSummary_FEO.Size = new Size(0, 20);
            labelSummary_FEO.TabIndex = 0;

            chartManufacturers_FEO.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartArea1.AxisX.Interval = 1D;
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisX.Title = "Производитель";
            chartArea1.AxisY.MajorGrid.Enabled = false;
            chartArea1.AxisY.Minimum = 0D;
            chartArea1.AxisY.Title = "Количество компьютеров, шт.";
            chartArea1.Name = "chartAreaManufacturers_FEO";
            chartManufacturers_FEO.ChartAreas.Add(chartArea1);
            chartManufacturers_FEO.Location = new Point(12, 122);
            chartManufacturers_FEO.Name = "chartManufacturers_FEO";
            series1.ChartArea = "chartAreaManufacturers_FEO";
            series1.IsValueShownAsLabel = true;
            series1.Name = "seriesComputers_FEO";
            chartManufacturers_FEO.Series.Add(series1);
            chartManufacturers_FEO.Size = new Size(636, 260);
            chartManufacturers_FEO.TabIndex = 1;
            chartManufacturers_FEO.Click += chartManufacturers_FEO_Click;

            buttonCloseStatistics_FEO.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCloseStatistics_FEO.DialogResult = DialogResult.Cancel;
            buttonCloseStatistics_FEO.Image = (Image)resources.GetObject("buttonCloseStatistics_FEO.Image");
            buttonCloseStatistics_FEO.Location = new Point(512, 387);
            buttonCloseStatistics_FEO.Name = "buttonCloseStatistics_FEO";
            buttonCloseStatistics_FEO.Size = new Size(136, 52);
            buttonCloseStatistics_FEO.TabIndex = 2;
            buttonCloseStatistics_FEO.Text = "Закрыть";
            buttonCloseStatistics_FEO.TextImageRelation = TextImageRelation.ImageBeforeText;
            buttonCloseStatistics_FEO.Click += buttonCloseStatistics_FEO_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCloseStatistics_FEO;
            ClientSize = new Size(660, 450);
            Controls.Add(labelSummary_FEO);
            Controls.Add(chartManufacturers_FEO);
            Controls.Add(buttonCloseStatistics_FEO);
            MinimumSize = new Size(480, 380);
            Name = "FormStatistics_FEO";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Статистика текущей выборки";
            ((System.ComponentModel.ISupportInitialize)chartManufacturers_FEO).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelSummary_FEO;
        private Chart chartManufacturers_FEO;
        private Button buttonCloseStatistics_FEO;
    }
}
