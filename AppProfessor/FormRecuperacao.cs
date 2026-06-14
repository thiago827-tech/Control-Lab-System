using System;
using System.Data.SQLite;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;
using System.Drawing; 

namespace AppProfessor
{
    //Herda do FormBase
    public partial class FormRecuperacao : FormBase
    {
        private string codigoGerado = "";
        private string usuarioEncontrado = "";
        private string emailEncontrado = "";

// CONFIGURAÇÃO DO EMISSOR: Conta de e-mail e chave de acesso que o sistema 
// vai usar como um "robô" para disparar os códigos de validação.
        private string emailRemetente = "controllabsystem@gmail.com";
        private string senhaAppGoogle = "irwvcedtwnrxznqu";

        public FormRecuperacao()
        {
            InitializeComponent();

            //  CONFIGURAÇÃO VISUAL (FormBase) 
            if (Cabecalho != null) Cabecalho.SendToBack();
            if (Titulo != null) this.Titulo.Text = "REDEFINIÇÃO DE SENHA";

            // Esconde o botão maximizar, remove bordas e centraliza
            if (btnMaximizar != null) btnMaximizar.Visible = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            // QUANDO A TELA ABRE: Esconde o Passo 2 e o Passo 3 (incluindo as Labels)
            lblCodigo.Visible = false; // A Label
            txtCodigo.Visible = false;
            btnValidarCodigo.Visible = false;

            lblNovaSenha.Visible = false; // A Label
            txtNovaSenha.Visible = false;

            lblConfirmaSenha.Visible = false; // A Label
            txtConfirmaNovaSenha.Visible = false;

            btnSalvarSenha.Visible = false;

            // Liga os botões às suas funções
            btnBuscar.Click += (s, e) => Etapa1_BuscarEEnviarCodigo();
            btnValidarCodigo.Click += (s, e) => Etapa2_ValidarCodigo();
            btnSalvarSenha.Click += (s, e) => Etapa3_SalvarNovaSenha();
        }

        //CONGELA O TAMANHO 
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Diz ao Windows que a janela não pode crescer nem diminuir
            this.MaximumSize = this.Size;
            this.MinimumSize = this.Size;
        }

        // BLOQUEIA AS BORDAS PARA O MOUSE 
        protected override void WndProc(ref Message m)
        {
            const int WM_NCHITTEST = 0x84;
            const int HTCLIENT = 0x1;

            if (m.Msg == WM_NCHITTEST)
            {
                base.WndProc(ref m);
                // Bloqueia as setas de redimensionamento do Windows
                if (m.Result.ToInt32() >= 10 && m.Result.ToInt32() <= 17)
                {
                    m.Result = (IntPtr)HTCLIENT;
                }
                return;
            }
            base.WndProc(ref m);
        }

        //  O PROFESSOR DIGITA QUEM É 
        private void Etapa1_BuscarEEnviarCodigo()
        {
            if (string.IsNullOrWhiteSpace(txtIdentificacao.Text))
            {
                MessageBox.Show("Digite seu Usuário ou E-mail para buscar!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SQLiteConnection conexao = new SQLiteConnection(BancoDeDados.StringConexao))
            {
                conexao.Open();
                string sql = "SELECT Usuario, Email FROM Professores WHERE Usuario = @id OR Email = @id";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@id", txtIdentificacao.Text.ToLower());

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            usuarioEncontrado = reader["Usuario"].ToString();
                            emailEncontrado = reader["Email"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("Professor não encontrado no banco de dados!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }
            }

            Random rnd = new Random();
            codigoGerado = rnd.Next(100000, 999999).ToString();

            try
            {
                MailMessage mensagem = new MailMessage();
                mensagem.From = new MailAddress(emailRemetente);
                mensagem.To.Add(emailEncontrado);
                mensagem.Subject = "Código de Recuperação - Control Lab System";
                mensagem.Body = $"Olá!\n\nSeu código de verificação é: {codigoGerado}";

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(emailRemetente, senhaAppGoogle);
                smtp.EnableSsl = true;
                smtp.Send(mensagem);

                MessageBox.Show("Enviamos um código para o seu e-mail! Por favor, digite-o na tela.", "E-mail Enviado", MessageBoxButtons.OK, MessageBoxIcon.Information);

               
                txtIdentificacao.Enabled = false;
                btnBuscar.Visible = false;

                
                lblCodigo.Visible = true; 
                txtCodigo.Visible = true;
                txtCodigo.Enabled = true;
                btnValidarCodigo.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao enviar o e-mail: " + ex.Message, "Falha", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // O PROFESSOR DIGITA O CÓDIGO QUE RECEBEU 
        private void Etapa2_ValidarCodigo()
        {
            if (txtCodigo.Text == codigoGerado)
            {
                MessageBox.Show("Código validado com sucesso! Agora crie sua nova senha.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtCodigo.Enabled = false;
                btnValidarCodigo.Visible = false;

                lblNovaSenha.Visible = true; 
                txtNovaSenha.Visible = true;

                lblConfirmaSenha.Visible = true; 
                txtConfirmaNovaSenha.Visible = true;

                btnSalvarSenha.Visible = true;
            }
            else
            {
                MessageBox.Show("O código está incorreto! Tente novamente.", "Acesso Negado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCodigo.Clear();
            }
        }

        //  O PROFESSOR ESCOLHE A SENHA E SALVA 
        private void Etapa3_SalvarNovaSenha()
        {
            if (string.IsNullOrWhiteSpace(txtNovaSenha.Text) || string.IsNullOrWhiteSpace(txtConfirmaNovaSenha.Text))
            {
                MessageBox.Show("Preencha a nova senha e a confirmação!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtNovaSenha.Text != txtConfirmaNovaSenha.Text)
            {
                MessageBox.Show("As senhas não coincidem!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // INÍCIO DA VALIDAÇÃO DE SEGURANÇA DA SENHA 
            string senha = txtNovaSenha.Text;
            bool temMaiuscula = false;
            bool temEspecial = false;

            foreach (char caractere in senha)
            {
                if (char.IsUpper(caractere)) temMaiuscula = true;
                if (!char.IsLetterOrDigit(caractere)) temEspecial = true;
            }

            if (senha.Length < 8 || !temMaiuscula || !temEspecial)
            {
                MessageBox.Show("Por segurança, a nova senha deve ter no mínimo 8 caracteres, contendo pelo menos 1 letra maiúscula e 1 caractere especial (ex: @, #, !).", "Senha Fraca", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNovaSenha.Clear();
                txtConfirmaNovaSenha.Clear(); // Limpa as duas caixas para ele tentar de novo
                txtNovaSenha.Focus();
                return;
            }
            //  FIM DA VALIDAÇÃO 

            using (SQLiteConnection conexao = new SQLiteConnection(BancoDeDados.StringConexao))
            {
                conexao.Open();
                string sql = "UPDATE Professores SET Senha = @senha WHERE Usuario = @usuario";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@senha", txtNovaSenha.Text);
                    cmd.Parameters.AddWithValue("@usuario", usuarioEncontrado);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Senha redefinida com sucesso! Redirecionando para o login...", "Concluído", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Close();
                }
            }
        }
    }
}
