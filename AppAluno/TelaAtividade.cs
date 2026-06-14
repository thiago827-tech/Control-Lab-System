using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AppAluno
{
    public class TelaAtividade : Form
    {
        private StreamWriter escritorServidor;
        private bool atividadeEnviada = false;
        private string arquivoSelecionado = "";
        private Label lblArquivo;

        // PERMITE ARRASTAR A JANELA SEM BORDA 
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        public TelaAtividade(StreamWriter escritor)
        {
            this.escritorServidor = escritor;

            //  CONFIGURAÇÕES DA JANELA 
            this.Size = new Size(450, 280);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true; // Fica por cima de tudo
            this.FormBorderStyle = FormBorderStyle.None; // Remove as bordas do Windows
            this.BackColor = Color.FromArgb(17, 24, 39); // Fundo azul escuro (igual ao do Professor)

            // Trava o tamanho
            this.MaximumSize = this.Size;
            this.MinimumSize = this.Size;

            // CRIANDO O CABEÇALHO 
            Panel pnlCabecalho = new Panel();
            pnlCabecalho.Height = 45;
            pnlCabecalho.Dock = DockStyle.Top;
            pnlCabecalho.BackColor = Color.FromArgb(30, 41, 59); // Azul um pouco mais claro pro topo
            pnlCabecalho.MouseDown += MoverJanela; // Permite arrastar clicando no fundo do cabeçalho

            Label lblTitulo = new Label();
            lblTitulo.Text = "ENTREGA DE ATIVIDADE";
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.MouseDown += MoverJanela; // Permite arrastar clicando no texto

            pnlCabecalho.Controls.Add(lblTitulo);
            this.Controls.Add(pnlCabecalho);

            // DESENHANDO OS TEXTOS 
            Label lblAviso = new Label();
            lblAviso.Text = "O professor solicitou o envio da atividade.\nSelecione seu arquivo e clique em Enviar!";
            lblAviso.AutoSize = false;
            lblAviso.Size = new Size(410, 50);
            lblAviso.Location = new Point(20, 70);
            lblAviso.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblAviso.ForeColor = Color.White;
            lblAviso.TextAlign = ContentAlignment.TopCenter;

            lblArquivo = new Label();
            lblArquivo.Text = "Nenhum arquivo selecionado.";
            lblArquivo.AutoSize = false;
            lblArquivo.Size = new Size(410, 25);
            lblArquivo.Location = new Point(20, 130);
            lblArquivo.Font = new Font("Segoe UI", 10, FontStyle.Italic);
            lblArquivo.ForeColor = Color.LightCoral; // Vermelho claro para combinar com o fundo escuro
            lblArquivo.TextAlign = ContentAlignment.MiddleCenter;

            // DESENHANDO OS BOTÕES 
            Button btnEscolher = new Button();
            btnEscolher.Text = "Escolher Arquivo";
            btnEscolher.Location = new Point(40, 190);
            btnEscolher.Size = new Size(150, 40);
            btnEscolher.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnEscolher.BackColor = Color.FromArgb(37, 99, 235); // Azul padrão do seu sistema
            btnEscolher.ForeColor = Color.White;
            btnEscolher.FlatStyle = FlatStyle.Flat;
            btnEscolher.FlatAppearance.BorderSize = 0; // Tira a borda preta
            btnEscolher.Cursor = Cursors.Hand;
            btnEscolher.Click += BtnEscolher_Click;

            Button btnEnviar = new Button();
            btnEnviar.Text = "ENVIAR";
            btnEnviar.Location = new Point(260, 190);
            btnEnviar.Size = new Size(150, 40);
            btnEnviar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnEnviar.BackColor = Color.FromArgb(34, 197, 94); // Verde de sucesso
            btnEnviar.ForeColor = Color.White;
            btnEnviar.FlatStyle = FlatStyle.Flat;
            btnEnviar.FlatAppearance.BorderSize = 0; // Tira a borda preta
            btnEnviar.Cursor = Cursors.Hand;
            btnEnviar.Click += BtnEnviar_Click;

            // Adiciona tudo na tela
            this.Controls.Add(lblAviso);
            this.Controls.Add(lblArquivo);
            this.Controls.Add(btnEscolher);
            this.Controls.Add(btnEnviar);
        }

        //  MÉTODOS VISUAIS E DE TRAVA 
        private void MoverJanela(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_NCHITTEST = 0x84;
            const int HTCLIENT = 0x1;

            if (m.Msg == WM_NCHITTEST)
            {
                base.WndProc(ref m);
                // Trava as bordas invisíveis para o aluno não conseguir redimensionar
                if (m.Result.ToInt32() >= 10 && m.Result.ToInt32() <= 17)
                    m.Result = (IntPtr)HTCLIENT;
                return;
            }
            base.WndProc(ref m);
        }

        // MÉTODOS DE AÇÃO 
        // Evento disparado quando o aluno clica no botão para escolher e anexar a atividade que vai devolver ao professor.
        private void BtnEscolher_Click(object sender, EventArgs e)
        {
            // O bloco "using" é uma boa prática: ele garante que a janela de seleção de arquivos 
            // será fechada e removida da memória do PC assim que o aluno terminar de usá-la.
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                // Deixa claro para o aluno qual é o objetivo desta janela
                ofd.Title = "Selecione o arquivo da sua atividade";

                // O código só continua se o aluno realmente escolher um arquivo e clicar no botão "Abrir" (OK)
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // --- INÍCIO DA TRAVA DE SEGURANÇA ---
                    // Captura os detalhes do arquivo que o aluno selecionou, especialmente o tamanho (peso) dele
                    FileInfo infoArquivo = new FileInfo(ofd.FileName);

                    // Mantemos a mesma regra do professor: 50MB como limite máximo 
                    // para evitar que arquivos gigantes travem a rede do laboratório durante o envio
                    long limiteMB = 50;
                    long limiteBytes = limiteMB * 1024 * 1024; // Conversão de MB para Bytes, que é a linguagem que o C# entende

                    // Confere se o arquivo do aluno quebrou a regra do tamanho máximo
                    if (infoArquivo.Length > limiteBytes)
                    {
                        // Converte o tamanho de volta para MB apenas para mostrar um aviso compreensível na tela do aluno
                        long tamanhoRealMB = infoArquivo.Length / 1024 / 1024;
                        MessageBox.Show($"O arquivo que você tentou selecionar é muito grande!\n\n" +
                                        $"Tamanho do seu arquivo: {tamanhoRealMB} MB\n" +
                                        $"Limite permitido pelo Professor: {limiteMB} MB\n\n" +
                                        $"O tamanho do arquivo excede o limite permitido. Compacte-o ou selecione outro menor.",
                                        "Ação Bloqueada - Limite Excedido",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);

                        // Interrompe a função na mesma hora. Se bater aqui, o arquivo não é salvo e o texto da tela continua o mesmo.
                        return;
                    }
                    // --- FIM DA TRAVA DE SEGURANÇA ---

                    // Se o arquivo for leve e passar no teste de segurança, o fluxo continua normalmente:

                    // Salva o caminho completo do arquivo na variável para podermos enviá-lo pela rede depois
                    arquivoSelecionado = ofd.FileName;

                    // Atualiza a tela do aluno mostrando apenas o nome do arquivo, escondendo aquelas pastas longas (ex: C:\Users\...)
                    lblArquivo.Text = Path.GetFileName(arquivoSelecionado);

                    // Dá um feedback visual bacana mudando a cor do texto para azul, indicando que o arquivo foi anexado com sucesso!
                    lblArquivo.ForeColor = Color.LightSkyBlue;
                }
            }
        }

        private async void BtnEnviar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(arquivoSelecionado))
            {
                MessageBox.Show("Você precisa escolher um arquivo antes de enviar!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // UX: Muda o visual do botão para dar feedback ao aluno enquanto carrega
                Button btn = (Button)sender;
                btn.Text = "ENVIANDO...";
                btn.BackColor = Color.Gray;
                btn.Enabled = false;

                // Prepara e envia o arquivo
                byte[] bytesArquivo = File.ReadAllBytes(arquivoSelecionado);
                string base64 = Convert.ToBase64String(bytesArquivo);
                string nomeArquivo = Path.GetFileName(arquivoSelecionado);

                await escritorServidor.WriteLineAsync($"ATIVIDADE|{nomeArquivo}|{base64}");

                atividadeEnviada = true;
                MessageBox.Show("Atividade enviada com sucesso ao Professor!", "Concluído", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); // Destrói o popup
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao enviar o arquivo: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Restaura o botão caso dê erro
                Button btn = (Button)sender;
                btn.Text = "ENVIAR";
                btn.BackColor = Color.FromArgb(34, 197, 94);
                btn.Enabled = true;
            }
        }

        private void InitializeComponent() { }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Impede Alt+F4 ou qualquer outra forma de fechar a janela
            if (!atividadeEnviada)
            {
                e.Cancel = true;
                MessageBox.Show("Você só pode fechar esta janela após enviar a atividade solicitada.", "Ação Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
