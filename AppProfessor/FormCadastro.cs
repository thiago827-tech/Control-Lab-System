using System;
using System.Data.SQLite;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;
using System.Drawing; // Necessário para a trava de tamanho (Size)

namespace AppProfessor
{
    // Herda do FormBase
    public partial class FormCadastro : FormBase
    {
        private string codigoGerado = ""; // Guarda o código de 6 dígitos

       // CONFIGURAÇÃO DO EMISSOR: Conta de e-mail e chave de acesso que o sistema 
       // vai usar como um "robô" para disparar os códigos de validação.
        private string emailRemetente = "controllabsystem@gmail.com";
        private string senhaAppGoogle = "irwvcedtwnrxznqu";

        public FormCadastro()
        {
            InitializeComponent();

            //  CONFIGURAÇÃO VISUAL (FormBase) 
            if (Cabecalho != null) Cabecalho.SendToBack();
            if (Titulo != null) this.Titulo.Text = "CADASTRO";

            if (btnMaximizar != null) btnMaximizar.Visible = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Oculta a área de código e o botão confirmar ao abrir a tela
            txtCodigo.Visible = false;
            btnConfirmarCadastro.Visible = false;

            // Liga os botões às funções
            btnEnviarCodigo.Click += (s, e) => EnviarCodigoParaEmail();
            btnConfirmarCadastro.Click += (s, e) => ValidarECadastrar();
        }

        // CONGELA O TAMANHO 
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Diz ao Windows que a janela não pode crescer nem diminuir
            this.MaximumSize = this.Size;
            this.MinimumSize = this.Size;
        }

        //  BLOQUEIA AS BORDAS PARA O MOUSE 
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

        private void EnviarCodigoParaEmail()
        {
            // Verifica se o professor preencheu tudo
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtMateria.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtSenha.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmaSenha.Text))
            {
                MessageBox.Show("Por favor, preencha todos os campos antes de enviar o código!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verifica se as senhas são iguais
            if (txtSenha.Text != txtConfirmaSenha.Text)
            {
                MessageBox.Show("As senhas não coincidem! Digite a mesma senha nos dois campos.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Verifica no banco de dados se o Usuário ou E-mail já existem ANTES de mandar o código
            using (SQLiteConnection conexao = new SQLiteConnection(BancoDeDados.StringConexao))
            {
                conexao.Open();
                string sqlVerifica = "SELECT COUNT(1) FROM Professores WHERE Usuario = @usuario OR Email = @email";
                using (SQLiteCommand cmd = new SQLiteCommand(sqlVerifica, conexao))
                {
                    cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text.ToLower());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.ToLower());

                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Este Nome de Usuário ou E-mail já está cadastrado no sistema!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            // Se passou por tudo, gera o código e envia o e-mail
            Random rnd = new Random();
            codigoGerado = rnd.Next(100000, 999999).ToString();

            try
            {
                MailMessage mensagem = new MailMessage();
                mensagem.From = new MailAddress(emailRemetente);
                mensagem.To.Add(txtEmail.Text);
                mensagem.Subject = "Código de Confirmação - Control Lab System";
                mensagem.Body = $"Olá, Professor(a)!\n\nSeu código para confirmar o cadastro no sistema é: {codigoGerado}";

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(emailRemetente, senhaAppGoogle);
                smtp.EnableSsl = true;
                smtp.Send(mensagem);


                // Revela o campo do código e o botão de confirmação
                txtCodigo.Visible = true;
                txtCodigo.Enabled = true; 
                btnConfirmarCadastro.Visible = true;

                // Desativa o botão "Enviar" para evitar spam e focar na confirmação
                btnEnviarCodigo.Enabled = false;
                btnEnviarCodigo.Text = "Código Enviado"; // Muda o texto para dar um feedback


                MessageBox.Show("Um código de 6 dígitos foi enviado para o seu e-mail. Digite-o para concluir o cadastro!", "E-mail Enviado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao enviar o e-mail: " + ex.Message, "Falha", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ValidarECadastrar()
        {
            //  INÍCIO DA VALIDAÇÃO DE SEGURANÇA DA SENHA 
            string senha = txtSenha.Text;
            bool temMaiuscula = false;
            bool temEspecial = false;

            // O código verifica todos os caracteres
            // digitados pelo user
            foreach (char caractere in senha)
            {
                if (char.IsUpper(caractere)) temMaiuscula = true;
                if (!char.IsLetterOrDigit(caractere)) temEspecial = true; // Se não for letra nem número, é caracter especial
            }

            // Se não passar em alguma das 3 regras, barra o cadastro na hora
            if (senha.Length < 8 || !temMaiuscula || !temEspecial)
            {
                MessageBox.Show("Por segurança, a senha deve ter no mínimo 8 caracteres, contendo pelo menos 1 letra maiúscula e 1 caractere especial (ex: @, #, !).", "Senha Fraca", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtSenha.Clear();
                txtSenha.Focus();
                return; // O 'return' impede o código de continuar
            }
            //FIM DA VALIDAÇÃO 

            // Verifica se ele já recebeu o código
            if (codigoGerado == "")
            {
                MessageBox.Show("Você precisa enviar o código para o seu e-mail primeiro!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Compara o código que ele digitou com o que o sistema gerou
            if (txtCodigo.Text == codigoGerado)
            {
                // Salva a nova senha no banco de dados em caso de sucesso
                using (SQLiteConnection conexao = new SQLiteConnection(BancoDeDados.StringConexao))
                {
                    conexao.Open();
                    string sql = "INSERT INTO Professores (Nome, Usuario, Senha, Materia, Email, Privilegio) VALUES ('Professor', @usuario, @senha, @materia, @email, 'Professor')";

                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conexao))
                    {
                        cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text.ToLower());
                        cmd.Parameters.AddWithValue("@senha", txtSenha.Text);
                        cmd.Parameters.AddWithValue("@materia", txtMateria.Text.ToLower());
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text.ToLower());

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Cadastro Bem Sucedido! Você já pode acessar o sistema.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.Close(); // Fecha a tela de Cadastro e volta para a tela de Login
                    }
                }
            }
            else
            {
                // Código errado
                MessageBox.Show("O código está incorreto! Verifique o e-mail e digite novamente.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCodigo.Clear(); // Limpa a caixinha para ele tentar de novo
            }
        }
    }
}
