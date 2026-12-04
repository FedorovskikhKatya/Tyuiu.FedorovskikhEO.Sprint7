namespace Tyuiu.FedorovskikhEO.Sprint7.Project.V12
{
    partial class FormAbout_FEO
    {
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout_FEO));
            pictureBoxDeveloper_FEO = new PictureBox();
            labelProject_FEO = new Label();
            buttonCloseAbout_FEO = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxDeveloper_FEO).BeginInit();
            SuspendLayout();

            pictureBoxDeveloper_FEO.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pictureBoxDeveloper_FEO.Image = (Image)resources.GetObject("pictureBoxDeveloper_FEO.Image");
            pictureBoxDeveloper_FEO.Location = new Point(16, 16);
            pictureBoxDeveloper_FEO.Name = "pictureBoxDeveloper_FEO";
            pictureBoxDeveloper_FEO.Size = new Size(190, 228);
            pictureBoxDeveloper_FEO.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxDeveloper_FEO.TabIndex = 0;
            pictureBoxDeveloper_FEO.TabStop = false;

            labelProject_FEO.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelProject_FEO.Location = new Point(224, 16);
            labelProject_FEO.Name = "labelProject_FEO";
            labelProject_FEO.Size = new Size(390, 228);
            labelProject_FEO.TabIndex = 1;
            labelProject_FEO.Text = resources.GetString("labelProject_FEO.Text");

            buttonCloseAbout_FEO.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCloseAbout_FEO.DialogResult = DialogResult.Cancel;
            buttonCloseAbout_FEO.Image = (Image)resources.GetObject("buttonCloseAbout_FEO.Image");
            buttonCloseAbout_FEO.Location = new Point(478, 256);
            buttonCloseAbout_FEO.Name = "buttonCloseAbout_FEO";
            buttonCloseAbout_FEO.Size = new Size(136, 52);
            buttonCloseAbout_FEO.TabIndex = 2;
            buttonCloseAbout_FEO.Text = "Закрыть";
            buttonCloseAbout_FEO.TextImageRelation = TextImageRelation.ImageBeforeText;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCloseAbout_FEO;
            ClientSize = new Size(630, 324);
            Controls.Add(pictureBoxDeveloper_FEO);
            Controls.Add(labelProject_FEO);
            Controls.Add(buttonCloseAbout_FEO);
            MinimumSize = new Size(620, 365);
            Name = "FormAbout_FEO";
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе";
            Load += FormAbout_FEO_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxDeveloper_FEO).EndInit();
            ResumeLayout(false);
        }

        private PictureBox pictureBoxDeveloper_FEO;
        private Label labelProject_FEO;
        private Button buttonCloseAbout_FEO;
    }
}
