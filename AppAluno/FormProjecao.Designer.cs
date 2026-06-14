namespace AppAluno
{
    partial class FormProjecao
    {

        private System.ComponentModel.IContainer components = null;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code


        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormProjecao));
            picTela = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picTela).BeginInit();
            SuspendLayout();
            
            // picTela
            
            picTela.Dock = DockStyle.Fill;
            picTela.Location = new Point(0, 0);
            picTela.Name = "picTela";
            picTela.Size = new Size(800, 450);
            picTela.SizeMode = PictureBoxSizeMode.StretchImage;
            picTela.TabIndex = 0;
            picTela.TabStop = false;
            
            // FormProjecao
            
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(picTela);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormProjecao";
            Text = "FormProjecao";
            TopMost = true;
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)picTela).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picTela;
    }
}
