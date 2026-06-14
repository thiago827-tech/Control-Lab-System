using System;
using System.Data.SQLite;
using System.Windows.Forms;
using System.Drawing;

namespace AppProfessor
{
    // Herda do FormBase
    public partial class FormLogin : FormBase
    {
        public FormLogin()
        {
            InitializeComponent();

            // CONFIGURAÇÃO VISUAL (FormBase)
            if (Cabecalho != null) Cabecalho.SendToBack();
            if (Titulo != null) this.Titulo.Text = "CONTROL LAB SYSTEM";

            // Esconde o botão maximizar, remove bordas e centraliza
            if (btnMaximizar != null) btnMaximizar.Visible = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            BancoDeDados.CriarBancoSeNaoExistir();
            CarregarLaboratorios();

            // o aviso vermelho some ao começar a digitar
            txtUsuario.TextChanged += (s, e) => lblErroLogin.Visible = false;
            txtSenha.TextChanged += (s, e) => lblErroLogin.Visible = false;

            // Liga os botões
            btnEntrar.Click += (s, e) => FazerLogin();

            btnCadastrar.Click += (s, e) =>
            {
                FormCadastro telaCadastro = new FormCadastro();
                telaCadastro.StartPosition = FormStartPosition.Manual;
                telaCadastro.Location = this.Location;

                this.Hide();
                telaCadastro.ShowDialog();
                this.Show();
            };

            btnRedefinir.Click += (s, e) =>
            {
                FormRecuperacao telaRecuperacao = new FormRecuperacao();
                telaRecuperacao.StartPosition = FormStartPosition.Manual;
                telaRecuperacao.Location = this.Location;

                this.Hide();
                telaRecuperacao.ShowDialog();
                this.Show();
            };
        }

        //CONGELA O TAMANHO 
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Diz ao Windows que a janela não pode crescer nem diminuir
            this.MaximumSize = this.Size;
            this.MinimumSize = this.Size;
        }

        //BLOQUEIA AS BORDAS PARA O MOUSE 
        protected override void WndProc(ref Message m)
        {
            const int WM_NCHITTEST = 0x84;
            const int HTCLIENT = 0x1;

            if (m.Msg == WM_NCHITTEST)
            {
                base.WndProc(ref m);
                // Bloqueia as setas de redimensionamento do Windows (códigos 10 a 17)
                if (m.Result.ToInt32() >= 10 && m.Result.ToInt32() <= 17)
                {
                    m.Result = (IntPtr)HTCLIENT;
                }
                return;
            }
            base.WndProc(ref m);
        }

        private void FazerLogin()
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Preencha o usuário e a senha!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SQLiteConnection conexao = new SQLiteConnection(BancoDeDados.StringConexao))
            {
                conexao.Open();

                string sql = "SELECT Privilegio FROM Professores WHERE Usuario = @usuario AND Senha = @senha";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text.ToLower());
                    cmd.Parameters.AddWithValue("@senha", txtSenha.Text);

                    object resultado = cmd.ExecuteScalar();

                    if (resultado != null)
                    {
                        string nivelAcesso = resultado.ToString();
                        string labSelecionado = cmbLaboratorio.SelectedItem.ToString();
                        // INÍCIO DO ROTEAMENTO
                        if (labSelecionado == "Acesso Administrativo")
                        {
                            if (nivelAcesso == "Admin")
                            {
                                FormAdmin telaAdmin = new FormAdmin();
                                telaAdmin.StartPosition = FormStartPosition.Manual;
                                telaAdmin.Location = this.Location;

                                this.Hide();
                                telaAdmin.ShowDialog();
                                this.Show();

                                // Força a caixinha a buscar novos laboratórios no banco ao fazer Logoff do Admin
                                CarregarLaboratorios();
                            }
                            else
                            {
                                MessageBox.Show("Você não tem privilégios de Administrador.\nPor favor, selecione qual laboratório você vai utilizar hoje.", "Acesso Negado", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                return;
                            }
                        }
                        else
                        {
                            // Abre a tela passando o laboratório para o Form1
                            Form1 telaLab = new Form1(labSelecionado);
                            telaLab.StartPosition = FormStartPosition.Manual;
                            telaLab.Location = this.Location;

                            this.Hide();
                            telaLab.ShowDialog();
                            this.Show();

                            // Atualiza a lista ao fazer Logoff do painel do Professor também!
                            CarregarLaboratorios();
                        }
                        // FIM DO ROTEAMENTO 

                        // Limpa os dados silenciosamente para quando o usuário fizer logoff
                        txtUsuario.Clear();
                        txtSenha.Clear();
                    }
                    else
                    {
                        // Limpa a senha
                        txtSenha.Clear();
                        // Acende o aviso vermelho para ele ficar na tela!
                        lblErroLogin.Visible = true;
                        // Coloca o cursor lá para o usuário digitar
                        txtSenha.Focus();
                    }
                }
            }
        }

        private void CarregarLaboratorios()
        {
            using (SQLiteConnection conexao = new SQLiteConnection(BancoDeDados.StringConexao))
            {
                conexao.Open();
                string sql = "SELECT Nome FROM Laboratorios";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, conexao))
                {
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        cmbLaboratorio.Items.Clear();
                        cmbLaboratorio.Items.Add("Acesso Administrativo");

                        while (reader.Read())
                        {
                            cmbLaboratorio.Items.Add(reader["Nome"].ToString());
                        }
                    }
                }
            }

            if (cmbLaboratorio.Items.Count > 0)
                cmbLaboratorio.SelectedIndex = 0;
        }
    }
}
