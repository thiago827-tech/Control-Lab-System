namespace AppProfessor
{
    partial class FormLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
            txtUsuario = new TextBox();
            txtSenha = new TextBox();
            btnEntrar = new Button();
            btnCadastrar = new Button();
            btnRedefinir = new Button();
            lblErroLogin = new Label();
            cmbLaboratorio = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            Cabecalho.SuspendLayout();
            SuspendLayout();
            // 
            // Cabecalho
            // 
            Cabecalho.Size = new Size(1091, 72);
            // 
            // btnMaximizar
            // 
            btnMaximizar.Location = new Point(968, 7);
            // 
            // Fechar
            // 
            Fechar.Location = new Point(1050, 2);
            // 
            // Minimizar
            // 
            Minimizar.Location = new Point(1012, 9);
            // 
            // Titulo
            // 
            Titulo.Location = new Point(390, 2);
            // 
            // txtUsuario
            // 
            txtUsuario.Cursor = Cursors.IBeam;
            txtUsuario.Location = new Point(453, 207);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(208, 23);
            txtUsuario.TabIndex = 0;
            // 
            // txtSenha
            // 
            txtSenha.Cursor = Cursors.IBeam;
            txtSenha.Location = new Point(453, 256);
            txtSenha.Name = "txtSenha";
            txtSenha.PasswordChar = '*';
            txtSenha.Size = new Size(208, 23);
            txtSenha.TabIndex = 1;
            // 
            // btnEntrar
            // 
            btnEntrar.BackColor = Color.FromArgb(37, 99, 235);
            btnEntrar.Cursor = Cursors.Hand;
            btnEntrar.FlatAppearance.BorderSize = 0;
            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEntrar.ForeColor = Color.White;
            btnEntrar.Location = new Point(400, 395);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(112, 30);
            btnEntrar.TabIndex = 2;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = false;
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = Color.FromArgb(37, 99, 235);
            btnCadastrar.Cursor = Cursors.Hand;
            btnCadastrar.FlatAppearance.BorderSize = 0;
            btnCadastrar.FlatStyle = FlatStyle.Flat;
            btnCadastrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCadastrar.ForeColor = Color.White;
            btnCadastrar.Location = new Point(475, 431);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(111, 40);
            btnCadastrar.TabIndex = 3;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            // 
            // btnRedefinir
            // 
            btnRedefinir.BackColor = Color.FromArgb(37, 99, 235);
            btnRedefinir.Cursor = Cursors.Hand;
            btnRedefinir.FlatAppearance.BorderSize = 0;
            btnRedefinir.FlatStyle = FlatStyle.Flat;
            btnRedefinir.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRedefinir.ForeColor = Color.White;
            btnRedefinir.Location = new Point(531, 395);
            btnRedefinir.Name = "btnRedefinir";
            btnRedefinir.Size = new Size(145, 30);
            btnRedefinir.TabIndex = 4;
            btnRedefinir.Text = "Esqueci a Senha";
            btnRedefinir.UseVisualStyleBackColor = false;
            // 
            // lblErroLogin
            // 
            lblErroLogin.AutoSize = true;
            lblErroLogin.FlatStyle = FlatStyle.System;
            lblErroLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblErroLogin.ForeColor = Color.Red;
            lblErroLogin.Location = new Point(322, 342);
            lblErroLogin.Name = "lblErroLogin";
            lblErroLogin.Size = new Size(457, 28);
            lblErroLogin.TabIndex = 5;
            lblErroLogin.Text = "Usuário ou senha incorretos. Tente novamente.";
            lblErroLogin.Visible = false;
            // 
            // cmbLaboratorio
            // 
            cmbLaboratorio.Cursor = Cursors.Hand;
            cmbLaboratorio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLaboratorio.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbLaboratorio.FormattingEnabled = true;
            cmbLaboratorio.Location = new Point(453, 300);
            cmbLaboratorio.Name = "cmbLaboratorio";
            cmbLaboratorio.Size = new Size(208, 31);
            cmbLaboratorio.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(363, 201);
            label2.Name = "label2";
            label2.Size = new Size(84, 28);
            label2.TabIndex = 8;
            label2.Text = "Usuario";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(378, 251);
            label3.Name = "label3";
            label3.Size = new Size(69, 28);
            label3.TabIndex = 9;
            label3.Text = "Senha";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(400, 303);
            label4.Name = "label4";
            label4.Size = new Size(45, 28);
            label4.TabIndex = 10;
            label4.Text = "Lab";
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(1097, 576);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cmbLaboratorio);
            Controls.Add(lblErroLogin);
            Controls.Add(btnRedefinir);
            Controls.Add(btnCadastrar);
            Controls.Add(btnEntrar);
            Controls.Add(txtSenha);
            Controls.Add(txtUsuario);
            Font = new Font("Microsoft Sans Serif", 8.25F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormLogin";
            Text = "FormLogin";
            Controls.SetChildIndex(txtUsuario, 0);
            Controls.SetChildIndex(txtSenha, 0);
            Controls.SetChildIndex(btnEntrar, 0);
            Controls.SetChildIndex(btnCadastrar, 0);
            Controls.SetChildIndex(btnRedefinir, 0);
            Controls.SetChildIndex(lblErroLogin, 0);
            Controls.SetChildIndex(cmbLaboratorio, 0);
            Controls.SetChildIndex(label2, 0);
            Controls.SetChildIndex(label3, 0);
            Controls.SetChildIndex(label4, 0);
            Controls.SetChildIndex(Cabecalho, 0);
            Cabecalho.ResumeLayout(false);
            Cabecalho.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsuario;
        private TextBox txtSenha;
        private Button btnEntrar;
        private Button btnCadastrar;
        private Button btnRedefinir;
        private Label lblErroLogin;
        private ComboBox cmbLaboratorio;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
