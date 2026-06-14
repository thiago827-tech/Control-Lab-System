namespace AppProfessor
{
    partial class FormRecuperacao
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRecuperacao));
            txtIdentificacao = new TextBox();
            btnBuscar = new Button();
            label1 = new Label();
            txtCodigo = new TextBox();
            btnValidarCodigo = new Button();
            txtNovaSenha = new TextBox();
            txtConfirmaNovaSenha = new TextBox();
            btnSalvarSenha = new Button();
            lblCodigo = new Label();
            lblNovaSenha = new Label();
            lblConfirmaSenha = new Label();
            Cabecalho.SuspendLayout();
            SuspendLayout();
            // 
            // Cabecalho
            // 
            Cabecalho.Size = new Size(1058, 72);
            // 
            // btnMaximizar
            // 
            btnMaximizar.Location = new Point(938, 2);
            // 
            // Fechar
            // 
            Fechar.Location = new Point(1020, 2);
            // 
            // Minimizar
            // 
            Minimizar.Location = new Point(982, 7);
            // 
            // Titulo
            // 
            Titulo.Location = new Point(374, 2);
            // 
            // txtIdentificacao
            // 
            txtIdentificacao.Cursor = Cursors.IBeam;
            txtIdentificacao.Location = new Point(353, 158);
            txtIdentificacao.Name = "txtIdentificacao";
            txtIdentificacao.Size = new Size(321, 27);
            txtIdentificacao.TabIndex = 0;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(37, 99, 235);
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(696, 154);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(115, 35);
            btnBuscar.TabIndex = 1;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(353, 127);
            label1.Name = "label1";
            label1.Size = new Size(180, 28);
            label1.TabIndex = 2;
            label1.Text = "E-mail ou Usuário";
            // 
            // txtCodigo
            // 
            txtCodigo.Cursor = Cursors.IBeam;
            txtCodigo.Location = new Point(353, 253);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(321, 27);
            txtCodigo.TabIndex = 3;
            // 
            // btnValidarCodigo
            // 
            btnValidarCodigo.BackColor = Color.FromArgb(37, 99, 235);
            btnValidarCodigo.FlatAppearance.BorderSize = 0;
            btnValidarCodigo.FlatStyle = FlatStyle.Flat;
            btnValidarCodigo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnValidarCodigo.ForeColor = Color.White;
            btnValidarCodigo.Location = new Point(696, 248);
            btnValidarCodigo.Name = "btnValidarCodigo";
            btnValidarCodigo.Size = new Size(115, 36);
            btnValidarCodigo.TabIndex = 4;
            btnValidarCodigo.Text = "Enviar";
            btnValidarCodigo.UseVisualStyleBackColor = false;
            // 
            // txtNovaSenha
            // 
            txtNovaSenha.Cursor = Cursors.IBeam;
            txtNovaSenha.Location = new Point(353, 350);
            txtNovaSenha.Name = "txtNovaSenha";
            txtNovaSenha.PasswordChar = '*';
            txtNovaSenha.Size = new Size(321, 27);
            txtNovaSenha.TabIndex = 5;
            // 
            // txtConfirmaNovaSenha
            // 
            txtConfirmaNovaSenha.Cursor = Cursors.IBeam;
            txtConfirmaNovaSenha.Location = new Point(353, 425);
            txtConfirmaNovaSenha.Name = "txtConfirmaNovaSenha";
            txtConfirmaNovaSenha.PasswordChar = '*';
            txtConfirmaNovaSenha.Size = new Size(321, 27);
            txtConfirmaNovaSenha.TabIndex = 6;
            // 
            // btnSalvarSenha
            // 
            btnSalvarSenha.BackColor = Color.FromArgb(37, 99, 235);
            btnSalvarSenha.FlatAppearance.BorderSize = 0;
            btnSalvarSenha.FlatStyle = FlatStyle.Flat;
            btnSalvarSenha.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSalvarSenha.ForeColor = Color.White;
            btnSalvarSenha.Location = new Point(449, 475);
            btnSalvarSenha.Name = "btnSalvarSenha";
            btnSalvarSenha.Size = new Size(140, 46);
            btnSalvarSenha.TabIndex = 7;
            btnSalvarSenha.Text = "Confirmar";
            btnSalvarSenha.UseVisualStyleBackColor = false;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCodigo.ForeColor = Color.White;
            lblCodigo.Location = new Point(353, 222);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(218, 28);
            lblCodigo.TabIndex = 8;
            lblCodigo.Text = "Código de Verificação";
            // 
            // lblNovaSenha
            // 
            lblNovaSenha.AutoSize = true;
            lblNovaSenha.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNovaSenha.ForeColor = Color.White;
            lblNovaSenha.Location = new Point(353, 319);
            lblNovaSenha.Name = "lblNovaSenha";
            lblNovaSenha.Size = new Size(125, 28);
            lblNovaSenha.TabIndex = 9;
            lblNovaSenha.Text = "Nova Senha";
            // 
            // lblConfirmaSenha
            // 
            lblConfirmaSenha.AutoSize = true;
            lblConfirmaSenha.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblConfirmaSenha.ForeColor = Color.White;
            lblConfirmaSenha.Location = new Point(353, 394);
            lblConfirmaSenha.Name = "lblConfirmaSenha";
            lblConfirmaSenha.Size = new Size(170, 28);
            lblConfirmaSenha.TabIndex = 10;
            lblConfirmaSenha.Text = "Confirmar Senha";
            // 
            // FormRecuperacao
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(1064, 575);
            Controls.Add(lblConfirmaSenha);
            Controls.Add(lblNovaSenha);
            Controls.Add(lblCodigo);
            Controls.Add(btnSalvarSenha);
            Controls.Add(txtConfirmaNovaSenha);
            Controls.Add(txtNovaSenha);
            Controls.Add(btnValidarCodigo);
            Controls.Add(txtCodigo);
            Controls.Add(label1);
            Controls.Add(btnBuscar);
            Controls.Add(txtIdentificacao);
            Cursor = Cursors.Hand;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormRecuperacao";
            Text = "FormRecuperacao";
            Controls.SetChildIndex(txtIdentificacao, 0);
            Controls.SetChildIndex(btnBuscar, 0);
            Controls.SetChildIndex(label1, 0);
            Controls.SetChildIndex(txtCodigo, 0);
            Controls.SetChildIndex(btnValidarCodigo, 0);
            Controls.SetChildIndex(txtNovaSenha, 0);
            Controls.SetChildIndex(txtConfirmaNovaSenha, 0);
            Controls.SetChildIndex(btnSalvarSenha, 0);
            Controls.SetChildIndex(lblCodigo, 0);
            Controls.SetChildIndex(lblNovaSenha, 0);
            Controls.SetChildIndex(lblConfirmaSenha, 0);
            Controls.SetChildIndex(Cabecalho, 0);
            Cabecalho.ResumeLayout(false);
            Cabecalho.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtIdentificacao;
        private Button btnBuscar;
        private Label label1;
        private TextBox txtCodigo;
        private Button btnValidarCodigo;
        private TextBox txtNovaSenha;
        private TextBox txtConfirmaNovaSenha;
        private Button btnSalvarSenha;
        private Label lblCodigo;
        private Label lblNovaSenha;
        private Label lblConfirmaSenha;
    }
}
