namespace AppProfessor
{
    partial class FormCadastro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCadastro));
            txtUsuario = new TextBox();
            txtMateria = new TextBox();
            txtEmail = new TextBox();
            txtSenha = new TextBox();
            txtConfirmaSenha = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnEnviarCodigo = new Button();
            txtCodigo = new TextBox();
            btnConfirmarCadastro = new Button();
            Cabecalho.SuspendLayout();
            SuspendLayout();
            // 
            // Cabecalho
            // 
            Cabecalho.Size = new Size(1239, 79);
            // 
            // btnMaximizar
            // 
            btnMaximizar.Anchor = AnchorStyles.Right;
            btnMaximizar.Location = new Point(1122, 0);
            // 
            // Fechar
            // 
            Fechar.Anchor = AnchorStyles.Right;
            Fechar.Location = new Point(1204, 0);
            // 
            // Minimizar
            // 
            Minimizar.Anchor = AnchorStyles.Right;
            Minimizar.Location = new Point(1166, 3);
            // 
            // Titulo
            // 
            Titulo.Location = new Point(464, 6);
            // 
            // txtUsuario
            // 
            txtUsuario.Anchor = AnchorStyles.None;
            txtUsuario.Cursor = Cursors.IBeam;
            txtUsuario.Location = new Point(502, 151);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(284, 27);
            txtUsuario.TabIndex = 0;
            // 
            // txtMateria
            // 
            txtMateria.Anchor = AnchorStyles.None;
            txtMateria.Cursor = Cursors.IBeam;
            txtMateria.Location = new Point(502, 212);
            txtMateria.Name = "txtMateria";
            txtMateria.Size = new Size(284, 27);
            txtMateria.TabIndex = 1;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.None;
            txtEmail.Cursor = Cursors.IBeam;
            txtEmail.Location = new Point(502, 269);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(284, 27);
            txtEmail.TabIndex = 2;
            // 
            // txtSenha
            // 
            txtSenha.Anchor = AnchorStyles.None;
            txtSenha.Cursor = Cursors.IBeam;
            txtSenha.Location = new Point(502, 329);
            txtSenha.Name = "txtSenha";
            txtSenha.PasswordChar = '*';
            txtSenha.Size = new Size(284, 27);
            txtSenha.TabIndex = 3;
            // 
            // txtConfirmaSenha
            // 
            txtConfirmaSenha.Anchor = AnchorStyles.None;
            txtConfirmaSenha.Cursor = Cursors.IBeam;
            txtConfirmaSenha.Location = new Point(502, 385);
            txtConfirmaSenha.Name = "txtConfirmaSenha";
            txtConfirmaSenha.PasswordChar = '*';
            txtConfirmaSenha.Size = new Size(284, 27);
            txtConfirmaSenha.TabIndex = 4;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(311, 151);
            label1.Name = "label1";
            label1.Size = new Size(176, 28);
            label1.TabIndex = 5;
            label1.Text = "Nome de Usuário";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(401, 212);
            label2.Name = "label2";
            label2.Size = new Size(86, 28);
            label2.TabIndex = 6;
            label2.Text = "Máteria";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(415, 269);
            label3.Name = "label3";
            label3.Size = new Size(72, 28);
            label3.TabIndex = 7;
            label3.Text = "E-mail";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(418, 329);
            label4.Name = "label4";
            label4.Size = new Size(69, 28);
            label4.TabIndex = 8;
            label4.Text = "Senha";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.None;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.White;
            label5.Location = new Point(317, 385);
            label5.Name = "label5";
            label5.Size = new Size(170, 28);
            label5.TabIndex = 9;
            label5.Text = "Confirmar Senha";
            // 
            // btnEnviarCodigo
            // 
            btnEnviarCodigo.Anchor = AnchorStyles.None;
            btnEnviarCodigo.BackColor = Color.FromArgb(37, 99, 235);
            btnEnviarCodigo.Cursor = Cursors.Hand;
            btnEnviarCodigo.FlatAppearance.BorderSize = 0;
            btnEnviarCodigo.FlatStyle = FlatStyle.Flat;
            btnEnviarCodigo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEnviarCodigo.ForeColor = Color.White;
            btnEnviarCodigo.Location = new Point(543, 436);
            btnEnviarCodigo.Name = "btnEnviarCodigo";
            btnEnviarCodigo.Size = new Size(198, 29);
            btnEnviarCodigo.TabIndex = 10;
            btnEnviarCodigo.Text = "Enviar";
            btnEnviarCodigo.UseVisualStyleBackColor = false;
            // 
            // txtCodigo
            // 
            txtCodigo.Anchor = AnchorStyles.None;
            txtCodigo.Cursor = Cursors.IBeam;
            txtCodigo.Enabled = false;
            txtCodigo.Location = new Point(502, 531);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.PlaceholderText = "Digite o Código Enviado no E-mail";
            txtCodigo.Size = new Size(284, 27);
            txtCodigo.TabIndex = 11;
            // 
            // btnConfirmarCadastro
            // 
            btnConfirmarCadastro.Anchor = AnchorStyles.None;
            btnConfirmarCadastro.BackColor = Color.FromArgb(37, 99, 235);
            btnConfirmarCadastro.Cursor = Cursors.Hand;
            btnConfirmarCadastro.FlatAppearance.BorderSize = 0;
            btnConfirmarCadastro.FlatStyle = FlatStyle.Flat;
            btnConfirmarCadastro.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConfirmarCadastro.ForeColor = Color.White;
            btnConfirmarCadastro.Location = new Point(543, 579);
            btnConfirmarCadastro.Name = "btnConfirmarCadastro";
            btnConfirmarCadastro.Size = new Size(198, 29);
            btnConfirmarCadastro.TabIndex = 12;
            btnConfirmarCadastro.Text = "Confirmar Cadastro";
            btnConfirmarCadastro.UseVisualStyleBackColor = false;
            // 
            // FormCadastro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(1245, 650);
            Controls.Add(btnConfirmarCadastro);
            Controls.Add(txtCodigo);
            Controls.Add(btnEnviarCodigo);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtConfirmaSenha);
            Controls.Add(txtSenha);
            Controls.Add(txtEmail);
            Controls.Add(txtMateria);
            Controls.Add(txtUsuario);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormCadastro";
            Text = "FormCadastro";
            Controls.SetChildIndex(txtUsuario, 0);
            Controls.SetChildIndex(txtMateria, 0);
            Controls.SetChildIndex(txtEmail, 0);
            Controls.SetChildIndex(txtSenha, 0);
            Controls.SetChildIndex(txtConfirmaSenha, 0);
            Controls.SetChildIndex(label1, 0);
            Controls.SetChildIndex(label2, 0);
            Controls.SetChildIndex(label3, 0);
            Controls.SetChildIndex(label4, 0);
            Controls.SetChildIndex(label5, 0);
            Controls.SetChildIndex(btnEnviarCodigo, 0);
            Controls.SetChildIndex(txtCodigo, 0);
            Controls.SetChildIndex(btnConfirmarCadastro, 0);
            Controls.SetChildIndex(Cabecalho, 0);
            Cabecalho.ResumeLayout(false);
            Cabecalho.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsuario;
        private TextBox txtMateria;
        private TextBox txtEmail;
        private TextBox txtSenha;
        private TextBox txtConfirmaSenha;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnEnviarCodigo;
        private TextBox txtCodigo;
        private Button btnConfirmarCadastro;
    }
}
