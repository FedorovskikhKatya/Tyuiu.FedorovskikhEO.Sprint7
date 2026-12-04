namespace Tyuiu.FedorovskikhEO.Sprint7.Project.V12
{
    partial class FormUserGuide_FEO
    {
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormUserGuide_FEO));
            textBoxGuide_FEO = new TextBox();
            buttonCloseGuide_FEO = new Button();
            SuspendLayout();
            // 
            // textBoxGuide_FEO
            // 
            textBoxGuide_FEO.AccessibleName = "Руководство пользователя";
            textBoxGuide_FEO.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxGuide_FEO.BackColor = SystemColors.Window;
            textBoxGuide_FEO.Location = new Point(12, 12);
            textBoxGuide_FEO.Multiline = true;
            textBoxGuide_FEO.Name = "textBoxGuide_FEO";
            textBoxGuide_FEO.ReadOnly = true;
            textBoxGuide_FEO.ScrollBars = ScrollBars.Vertical;
            textBoxGuide_FEO.Size = new Size(596, 388);
            textBoxGuide_FEO.TabIndex = 1;
            textBoxGuide_FEO.Text = resources.GetString("textBoxGuide_FEO.Text");
            // 
            // buttonCloseGuide_FEO
            // 
            buttonCloseGuide_FEO.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCloseGuide_FEO.DialogResult = DialogResult.Cancel;
            buttonCloseGuide_FEO.Image = (Image)resources.GetObject("buttonCloseGuide_FEO.Image");
            buttonCloseGuide_FEO.Location = new Point(472, 410);
            buttonCloseGuide_FEO.Name = "buttonCloseGuide_FEO";
            buttonCloseGuide_FEO.Size = new Size(136, 52);
            buttonCloseGuide_FEO.TabIndex = 0;
            buttonCloseGuide_FEO.Text = "Закрыть";
            buttonCloseGuide_FEO.TextImageRelation = TextImageRelation.ImageBeforeText;
            buttonCloseGuide_FEO.Click += buttonCloseGuide_FEO_Click;
            // 
            // FormUserGuide_FEO
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCloseGuide_FEO;
            ClientSize = new Size(620, 474);
            Controls.Add(textBoxGuide_FEO);
            Controls.Add(buttonCloseGuide_FEO);
            MinimumSize = new Size(400, 310);
            Name = "FormUserGuide_FEO";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Руководство пользователя";
            Load += FormUserGuide_FEO_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox textBoxGuide_FEO;
        private Button buttonCloseGuide_FEO;
    }
}
