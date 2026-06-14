namespace AppProfessor
{
    partial class FormLaboratorios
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLaboratorios));
            dgvLabs = new DataGridView();
            txtNomeLab = new TextBox();
            label1 = new Label();
            btnSalvar = new Button();
            btnEditar = new Button();
            btnExcluir = new Button();
            btnVoltar = new Button();
            Cabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLabs).BeginInit();
            SuspendLayout();
            // 
            // Cabecalho
            // 
            Cabecalho.Size = new Size(1125, 72);
            // 
            // btnMaximizar
            // 
            btnMaximizar.Location = new Point(1008, -1);
            // 
            // Fechar
            // 
            Fechar.Location = new Point(1090, 0);
            // 
            // Minimizar
            // 
            Minimizar.Location = new Point(1052, 2);
            // 
            // Titulo
            // 
            Titulo.Location = new Point(407, 2);
            // 
            // dgvLabs
            // 
            dgvLabs.AllowUserToAddRows = false;
            dgvLabs.AllowUserToDeleteRows = false;
            dgvLabs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLabs.BackgroundColor = Color.FromArgb(12, 18, 32);
            dgvLabs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLabs.Location = new Point(51, 81);
            dgvLabs.Name = "dgvLabs";
            dgvLabs.ReadOnly = true;
            dgvLabs.RowHeadersWidth = 51;
            dgvLabs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLabs.Size = new Size(1030, 351);
            dgvLabs.TabIndex = 0;
            // 
            // txtNomeLab
            // 
            txtNomeLab.Cursor = Cursors.IBeam;
            txtNomeLab.Location = new Point(410, 453);
            txtNomeLab.Name = "txtNomeLab";
            txtNomeLab.Size = new Size(251, 27);
            txtNomeLab.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(335, 452);
            label1.Name = "label1";
            label1.Size = new Size(69, 28);
            label1.TabIndex = 2;
            label1.Text = "Nome";
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = Color.FromArgb(37, 99, 235);
            btnSalvar.Cursor = Cursors.Hand;
            btnSalvar.FlatAppearance.BorderSize = 0;
            btnSalvar.FlatStyle = FlatStyle.Flat;
            btnSalvar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSalvar.ForeColor = Color.White;
            btnSalvar.Location = new Point(667, 453);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(94, 27);
            btnSalvar.TabIndex = 8;
            btnSalvar.Text = "Adicionar";
            btnSalvar.UseVisualStyleBackColor = false;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.FromArgb(37, 99, 235);
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(409, 514);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(129, 29);
            btnEditar.TabIndex = 9;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            // 
            // btnExcluir
            // 
            btnExcluir.BackColor = Color.FromArgb(37, 99, 235);
            btnExcluir.Cursor = Cursors.Hand;
            btnExcluir.FlatAppearance.BorderSize = 0;
            btnExcluir.FlatStyle = FlatStyle.Flat;
            btnExcluir.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExcluir.ForeColor = Color.White;
            btnExcluir.Location = new Point(565, 514);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(129, 29);
            btnExcluir.TabIndex = 10;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            // 
            // btnVoltar
            // 
            btnVoltar.BackColor = Color.FromArgb(37, 99, 235);
            btnVoltar.Cursor = Cursors.Hand;
            btnVoltar.FlatAppearance.BorderSize = 0;
            btnVoltar.FlatStyle = FlatStyle.Flat;
            btnVoltar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVoltar.ForeColor = Color.White;
            btnVoltar.Location = new Point(975, 544);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(129, 29);
            btnVoltar.TabIndex = 11;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = false;
            // 
            // FormLaboratorios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(1131, 601);
            Controls.Add(btnVoltar);
            Controls.Add(btnExcluir);
            Controls.Add(btnEditar);
            Controls.Add(btnSalvar);
            Controls.Add(label1);
            Controls.Add(txtNomeLab);
            Controls.Add(dgvLabs);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormLaboratorios";
            Text = "FormLaboratorios";
            Controls.SetChildIndex(dgvLabs, 0);
            Controls.SetChildIndex(txtNomeLab, 0);
            Controls.SetChildIndex(label1, 0);
            Controls.SetChildIndex(btnSalvar, 0);
            Controls.SetChildIndex(btnEditar, 0);
            Controls.SetChildIndex(btnExcluir, 0);
            Controls.SetChildIndex(btnVoltar, 0);
            Controls.SetChildIndex(Cabecalho, 0);
            Cabecalho.ResumeLayout(false);
            Cabecalho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLabs).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvLabs;
        private TextBox txtNomeLab;
        private Label label1;
        private Button btnSalvar;
        private Button btnEditar;
        private Button btnExcluir;
        private Button btnVoltar;
    }
}
