namespace AppProfessor
{
    partial class FormMaquinas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMaquinas));
            btnCaptura = new Button();
            dgvMaquinas = new DataGridView();
            txtNomePC = new TextBox();
            txtMAC = new TextBox();
            cmbLaboratorio = new ComboBox();
            btnAdicionar = new Button();
            btnExcluir = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnGerenciarLabs = new Button();
            btnVoltar = new Button();
            Cabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMaquinas).BeginInit();
            SuspendLayout();
            // 
            // Cabecalho
            // 
            Cabecalho.Size = new Size(1218, 68);
            // 
            // btnMaximizar
            // 
            btnMaximizar.Location = new Point(1095, 5);
            // 
            // Fechar
            // 
            Fechar.Location = new Point(1177, 5);
            // 
            // Minimizar
            // 
            Minimizar.Location = new Point(1139, 8);
            // 
            // Titulo
            // 
            Titulo.Location = new Point(454, 0);
            // 
            // btnCaptura
            // 
            btnCaptura.BackColor = Color.FromArgb(37, 99, 235);
            btnCaptura.FlatAppearance.BorderSize = 0;
            btnCaptura.FlatStyle = FlatStyle.Flat;
            btnCaptura.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCaptura.ForeColor = Color.White;
            btnCaptura.Location = new Point(539, 430);
            btnCaptura.Name = "btnCaptura";
            btnCaptura.Size = new Size(204, 41);
            btnCaptura.TabIndex = 0;
            btnCaptura.Text = "Iniciar Captura Automática";
            btnCaptura.UseVisualStyleBackColor = false;
            // 
            // dgvMaquinas
            // 
            dgvMaquinas.AllowUserToAddRows = false;
            dgvMaquinas.AllowUserToDeleteRows = false;
            dgvMaquinas.AllowUserToOrderColumns = true;
            dgvMaquinas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMaquinas.BackgroundColor = Color.FromArgb(12, 18, 32);
            dgvMaquinas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMaquinas.Location = new Point(64, 77);
            dgvMaquinas.Name = "dgvMaquinas";
            dgvMaquinas.ReadOnly = true;
            dgvMaquinas.RowHeadersWidth = 51;
            dgvMaquinas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMaquinas.Size = new Size(1089, 337);
            dgvMaquinas.TabIndex = 1;
            // 
            // txtNomePC
            // 
            txtNomePC.Cursor = Cursors.IBeam;
            txtNomePC.Location = new Point(179, 433);
            txtNomePC.Name = "txtNomePC";
            txtNomePC.Size = new Size(170, 27);
            txtNomePC.TabIndex = 2;
            // 
            // txtMAC
            // 
            txtMAC.Cursor = Cursors.IBeam;
            txtMAC.Location = new Point(179, 479);
            txtMAC.Name = "txtMAC";
            txtMAC.Size = new Size(170, 27);
            txtMAC.TabIndex = 3;
            // 
            // cmbLaboratorio
            // 
            cmbLaboratorio.Cursor = Cursors.IBeam;
            cmbLaboratorio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLaboratorio.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbLaboratorio.FormattingEnabled = true;
            cmbLaboratorio.Location = new Point(179, 521);
            cmbLaboratorio.Name = "cmbLaboratorio";
            cmbLaboratorio.Size = new Size(170, 31);
            cmbLaboratorio.TabIndex = 4;
            // 
            // btnAdicionar
            // 
            btnAdicionar.BackColor = Color.FromArgb(37, 99, 235);
            btnAdicionar.Cursor = Cursors.Hand;
            btnAdicionar.FlatAppearance.BorderSize = 0;
            btnAdicionar.FlatStyle = FlatStyle.Flat;
            btnAdicionar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdicionar.ForeColor = Color.White;
            btnAdicionar.Location = new Point(201, 569);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(117, 40);
            btnAdicionar.TabIndex = 5;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = false;
            // 
            // btnExcluir
            // 
            btnExcluir.BackColor = Color.FromArgb(37, 99, 235);
            btnExcluir.Cursor = Cursors.Hand;
            btnExcluir.FlatAppearance.BorderSize = 0;
            btnExcluir.FlatStyle = FlatStyle.Flat;
            btnExcluir.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExcluir.ForeColor = Color.White;
            btnExcluir.Location = new Point(507, 565);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(125, 44);
            btnExcluir.TabIndex = 6;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(65, 433);
            label1.Name = "label1";
            label1.Size = new Size(108, 28);
            label1.TabIndex = 7;
            label1.Text = "Hostname";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(70, 479);
            label2.Name = "label2";
            label2.Size = new Size(103, 28);
            label2.TabIndex = 8;
            label2.Text = "End. MAC";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(123, 520);
            label3.Name = "label3";
            label3.Size = new Size(45, 28);
            label3.TabIndex = 9;
            label3.Text = "Lab";
            // 
            // btnGerenciarLabs
            // 
            btnGerenciarLabs.BackColor = Color.FromArgb(37, 99, 235);
            btnGerenciarLabs.Cursor = Cursors.Hand;
            btnGerenciarLabs.FlatAppearance.BorderSize = 0;
            btnGerenciarLabs.FlatStyle = FlatStyle.Flat;
            btnGerenciarLabs.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGerenciarLabs.ForeColor = Color.White;
            btnGerenciarLabs.Location = new Point(662, 565);
            btnGerenciarLabs.Name = "btnGerenciarLabs";
            btnGerenciarLabs.Size = new Size(141, 44);
            btnGerenciarLabs.TabIndex = 10;
            btnGerenciarLabs.Text = "Gerenciar Labs";
            btnGerenciarLabs.UseVisualStyleBackColor = false;
            btnGerenciarLabs.Click += btnGerenciarLabs_Click;
            // 
            // btnVoltar
            // 
            btnVoltar.BackColor = Color.FromArgb(37, 99, 235);
            btnVoltar.Cursor = Cursors.Hand;
            btnVoltar.FlatAppearance.BorderSize = 0;
            btnVoltar.FlatStyle = FlatStyle.Flat;
            btnVoltar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVoltar.ForeColor = Color.White;
            btnVoltar.Location = new Point(1082, 565);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(133, 44);
            btnVoltar.TabIndex = 11;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = false;
            // 
            // FormMaquinas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(1224, 615);
            Controls.Add(btnVoltar);
            Controls.Add(btnGerenciarLabs);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnExcluir);
            Controls.Add(btnAdicionar);
            Controls.Add(cmbLaboratorio);
            Controls.Add(txtMAC);
            Controls.Add(txtNomePC);
            Controls.Add(dgvMaquinas);
            Controls.Add(btnCaptura);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormMaquinas";
            Text = "FormMaquinas";
            Controls.SetChildIndex(btnCaptura, 0);
            Controls.SetChildIndex(dgvMaquinas, 0);
            Controls.SetChildIndex(txtNomePC, 0);
            Controls.SetChildIndex(txtMAC, 0);
            Controls.SetChildIndex(cmbLaboratorio, 0);
            Controls.SetChildIndex(btnAdicionar, 0);
            Controls.SetChildIndex(btnExcluir, 0);
            Controls.SetChildIndex(label1, 0);
            Controls.SetChildIndex(label2, 0);
            Controls.SetChildIndex(label3, 0);
            Controls.SetChildIndex(btnGerenciarLabs, 0);
            Controls.SetChildIndex(btnVoltar, 0);
            Controls.SetChildIndex(Cabecalho, 0);
            Cabecalho.ResumeLayout(false);
            Cabecalho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMaquinas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCaptura;
        private DataGridView dgvMaquinas;
        private TextBox txtNomePC;
        private TextBox txtMAC;
        private ComboBox cmbLaboratorio;
        private Button btnAdicionar;
        private Button btnExcluir;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnGerenciarLabs;
        private Button btnVoltar;
    }
}
