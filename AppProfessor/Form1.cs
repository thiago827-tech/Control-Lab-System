using System.Data.SQLite;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text;

namespace AppProfessor
{
    // A classe principal da tela do professor herda de 'FormBase' (que possui o cabeçalho e estilização padrão)
    public partial class Form1 : FormBase
    {
        //PROPRIEDADES E VARIÁVEIS DE REDE
        private TcpListener servidor; // Canal TCP principal: Escuta conexões fixas das máquinas dos alunos
        private UdpClient ouvinteUDP; // Canal UDP: Usado para "gritar" na rede e achar os alunos via broadcast

        // --- GERENCIAMENTO DE FLUXO DOS ALUNOS ---
        private List<StreamWriter> alunosConectados = new List<StreamWriter>();

        private Dictionary<string, StreamWriter> alunosMapeados = new Dictionary<string, StreamWriter>();

        // Lista de hostnames autorizados para este laboratório.
        // Exemplo: LAB1-PC01, LAB1-PC02...
        private HashSet<string> maquinasDestaSala = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Lista de MACs autorizados para este laboratório.
        // Essa é a validação mais forte, porque o MAC identifica melhor a máquina física.
        private HashSet<string> macsDestaSala = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        //TRANSMISSÃO E ARQUIVOS
        private MotorNDI motorTransmissao = new MotorNDI(); // Instância do protocolo NDI para transmitir a tela do professor em alta qualidade e baixa latência
        private bool telaSendoTransmitida = false; // Flag para rastrear se o professor está transmitindo a sua tela no momento
        private bool aulaEstaBloqueada = false; // Flag para rastrear se as telas dos alunos estão travadas
        private string pastaDestinoAtividades = ""; // Guarda o caminho da pasta escolhida pelo professor para salvar as tarefas recolhidas
        //Flag: ela serve para indicar o status ou a condição atual de alguma coisa.
        //No código do professor, as flags são variáveis do tipo booleano (bool), o que significa que elas só podem guardar 
        //dois valores: true (verdadeiro / bandeira levantada) ou false (falso / bandeira abaixada).
        
        // Propriedade que armazena qual laboratório está aberto nesta sessão (Ex: "LAB 1")
        public string LaboratorioAtual { get; private set; }

        // Construtor: Inicializa a tela recebendo o laboratório selecionado no menu anterior.
        public Form1(string labSelecionado)
        {
            InitializeComponent();

            // Armazena o laboratório atual repassado
            LaboratorioAtual = labSelecionado;

            // Envia o cabeçalho do FormBase para trás para garantir que o layout renderize de ponta a ponta sem bugar com o painel lateral
            Cabecalho.SendToBack();

            // Altera dinamicamente o título herdado do FormBase para exibir o laboratório atual
            this.Titulo.Text = $"MONITORAMENTO - {LaboratorioAtual}";

            // Busca no banco SQLite apenas as máquinas autorizadas a estarem nesta sala
            CarregarListaVip();

            // Vincula o clique do botão sair para retornar à tela de Login
            btnSair.Click += (s, e) => VoltarAoLogin();

            // Inicializa as threads assíncronas de rede
            IniciarDescobertaUDP();
            IniciarServidor();

            // VINCULAÇÃO DOS EVENTOS DOS BOTÕES LATERAIS
            
            // Botão Bloquear: Atualiza a flag e envia via string TCP o comando para travar todas as máquinas da sala
            btnBloquear.Click += (s, e) =>
            {
                aulaEstaBloqueada = true;
                EnviarComandoParaTodos("BLOQUEAR");
            };

            // Botão Desbloquear: Atualiza a flag e libera as telas dos alunos
            btnDesbloquear.Click += (s, e) =>
            {
                aulaEstaBloqueada = false;
                EnviarComandoParaTodos("DESBLOQUEAR");
            };

            // Botão Enviar Arquivo: Abre a janela para selecionar o material e transmite
            btnEnviarArquivo.Click += (s, e) => EscolherEEnviarArquivo();
            
            // Botão Receber Atividades: Dispara o recolhimento geral de arquivos
            btnRecolherAtividades.Click += (s, e) => SolicitarAtividades();
            
            // Relógio de Monitoramento: A cada 5 segundos ordena que todos os computadores tirem um print de suas telas e enviem de volta
            timerMonitoramento.Tick += (s, e) => EnviarComandoParaTodos("TIRAR_FOTO");
        }

        // Evento executado assim que a janela é criada fisicamente no Windows
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            this.Fechar.Click -= this.Fechar_Click; // Remove a função padrão de fechar o app inteiro da janela pai
            this.Fechar.Click += (s, ev) => VoltarAoLogin(); // Faz o botão 'X' superior voltar com segurança para a tela de login
        }

        // Esconde ou fecha a tela de monitoramento e reabre a tela de autenticação inicial.
        private void VoltarAoLogin()
        {
            Form telaLogin = Application.OpenForms["FormLogin"];
            if (telaLogin != null) telaLogin.Show(); // Se o form de login já existir na memória, apenas mostra ele
            else
            {
                FormLogin novoLogin = new FormLogin(); // Se não, cria uma nova instância
                novoLogin.Show();
            }
            this.Close(); // Fecha a tela atual de monitoramento
        }

        // MÓDULO DA CATRACA (LISTA VIP)
        // Consulta o banco de dados e monta em memória uma lista com os hostnames 
        // das máquinas que pertencem estritamente a este laboratório.
        private void CarregarListaVip()
        {
            maquinasDestaSala.Clear();
            macsDestaSala.Clear();

            using (SQLiteConnection conexao = new SQLiteConnection(BancoDeDados.StringConexao))
            {
                conexao.Open();

                // Carrega as máquinas cadastradas no laboratório atual.
                // Buscamos tanto o Hostname quanto o Endereço MAC,
                // O UDP vai usar essas informações para decidir se responde ou ignora o aluno.
                string sql = @"
            SELECT m.Hostname, m.EndMac 
            FROM Maquinas m
            JOIN Laboratorios l ON m.LabId = l.Id
            WHERE l.Nome = @lab";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@lab", LaboratorioAtual);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string hostname = NormalizarHostname(reader["Hostname"].ToString());
                            string mac = NormalizarMac(reader["EndMac"].ToString());

                            if (!string.IsNullOrWhiteSpace(hostname))
                            {
                                maquinasDestaSala.Add(hostname);
                            }

                            if (!string.IsNullOrWhiteSpace(mac))
                            {
                                macsDestaSala.Add(mac);
                            }
                        }
                    }
                }
            }
        }

        private string NormalizarHostname(string hostname)
        {
            return string.IsNullOrWhiteSpace(hostname)
                ? ""
                : hostname.Trim().ToUpper();
        }

        private string NormalizarMac(string mac)
        {
            return string.IsNullOrWhiteSpace(mac)
                ? ""
                : mac.Trim().ToUpper().Replace("-", ":");
        }

        private string GerarNomeCanalTransmissao()
        {
            // Centraliza o nome do canal NDI em um único lugar.
            // Assim, tanto o botão transmitir quanto alunos que conectarem depois usam o mesmo padrão.
            return $"{LaboratorioAtual}_PROFESSOR".Trim().ToUpper();
        }

        private bool MaquinaPertenceAoLaboratorio(string hostname, string mac)
        {
            string hostnameNormalizado = NormalizarHostname(hostname);
            string macNormalizado = NormalizarMac(mac);

            // Se o aluno enviou MAC, usamos o MAC como validação principal.
            // Isso evita que uma máquina tente entrar apenas copiando o nome de outra.
            if (!string.IsNullOrWhiteSpace(macNormalizado) && macNormalizado != "DESCONHECIDO")
            {
                return macsDestaSala.Contains(macNormalizado);
            }

            // Plano B para clientes antigos ou casos onde o MAC não foi identificado.
            // Não é tão forte quanto o MAC, mas mantém compatibilidade com o monitoramento atual.
            return maquinasDestaSala.Contains(hostnameNormalizado);
        }

        // MÓDULO DE RECOLHIMENTO DE ATIVIDADES GERAIS E INDIVIDUAIS
        // Solicita arquivos de tarefas para TODAS as máquinas conectadas no laboratório.
        private void SolicitarAtividades()
        {
            using (FolderBrowserDialog seletorDePasta = new FolderBrowserDialog())
            {
                seletorDePasta.Description = "Escolha a pasta onde os trabalhos de TODOS os alunos serão salvos:";
                if (seletorDePasta.ShowDialog() == DialogResult.OK)
                {
                    pastaDestinoAtividades = seletorDePasta.SelectedPath; // Salva o caminho do diretório
                    EnviarComandoParaTodos("PEDIR_ATIVIDADE"); // Envia o sinal de comando para os clientes abrirem a tela de upload
                    MessageBox.Show("Solicitação enviada com sucesso para TODOS os alunos!", "Aguardando Arquivos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        /// Solicita o arquivo de tarefa usando o menu de clique direito focado em apenas uma máquina específica.
        private void SolicitarAtividadeIndividual(string nomePc)
        {
            using (FolderBrowserDialog seletorDePasta = new FolderBrowserDialog())
            {
                seletorDePasta.Description = $"Escolha a pasta onde o trabalho de {nomePc} será salvo:";
                if (seletorDePasta.ShowDialog() == DialogResult.OK)
                {
                    pastaDestinoAtividades = seletorDePasta.SelectedPath;
                    EnviarComandoIndividual(nomePc, "PEDIR_ATIVIDADE"); // Envia o sinal focado apenas para aquele Hostname
                    MessageBox.Show($"Solicitação enviada com sucesso APENAS para {nomePc}!", "Aguardando Arquivo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // DESCOBERTA DINÂMICA (UDP)
        //Roda um serviço em segundo plano via protocolo UDP na porta 5001. 
        //quando um aplicativo de aluno inicia no laboratório,
        //ele manda um broadcast perguntando onde o professor está
        //este método intercepta o chamado e responde informando seu IP.
        private void IniciarDescobertaUDP()
        {
            Task.Run(async () =>
            {
                try
                {
                    ouvinteUDP = new UdpClient(5001);

                    while (true)
                    {
                        var resultado = await ouvinteUDP.ReceiveAsync();
                        string mensagem = Encoding.UTF8.GetString(resultado.Buffer);

                        // QUEM_E_O_PROFESSOR|NOME_DO_PC|MAC_ADDRESS
                        //
                        // Exemplo:
                        // QUEM_E_O_PROFESSOR|LAB1-PC03|AA:BB:CC:DD:EE:FF
                        if (mensagem.StartsWith("QUEM_E_O_PROFESSOR|"))
                        {
                            string[] partes = mensagem.Split('|');

                            if (partes.Length >= 3)
                            {
                                string nomePc = NormalizarHostname(partes[1]);
                                string macPc = NormalizarMac(partes[2]);

                                // Aqui está a "catraca" antes mesmo da conexão TCP.
                                // O professor só responde ao aluno se ele pertencer ao laboratório aberto.
                                if (MaquinaPertenceAoLaboratorio(nomePc, macPc))
                                {
                                    byte[] resposta = Encoding.UTF8.GetBytes("SOU_O_PROFESSOR");
                                    await ouvinteUDP.SendAsync(resposta, resposta.Length, resultado.RemoteEndPoint);
                                }

                                // Se não pertence a este laboratório, simplesmente ignora.
                                // Assim, se LAB1 e LAB2 estiverem ativos na mesma rede,
                                // o professor do LAB1 não responde para máquina cadastrada no LAB2.
                            }
                        }
                    }
                }
                catch
                {
                    // Ignora erros comuns de fechamento de socket quando a tela do professor é encerrada.
                }
            });
        }

        // CONEXÃO REAL E MAPEAMENTO (TCP)
        /// Inicia o servidor TCP na porta 5000 para aceitar conexões permanentes
        // quando o aluno descobre o IP do professor (via UDP)
        /// ele conecta neste canal estável para receber ordens e mandar dados
        private async void IniciarServidor()
        {
            try
            {
                servidor = new TcpListener(IPAddress.Any, 5000); // Escuta em qualquer placa de rede do PC na porta 5000
                servidor.Start();
                while (true)
                {
                    TcpClient clienteAluno = await servidor.AcceptTcpClientAsync(); // Aguarda um aluno conectar
                    StreamWriter escritor = new StreamWriter(clienteAluno.GetStream()) { AutoFlush = true }; // Canal de escrita direta de mensagens para este aluno

                    alunosConectados.Add(escritor); // Registra na lista global de conexões ativas

                    // Se o professor bloqueou a sala anteriormente e um aluno conectar atrasado, ele já recebe a ordem de bloqueio imediatamente
                    if (aulaEstaBloqueada) await escritor.WriteLineAsync("BLOQUEAR");
                    
                    // Pede a primeira imagem de monitoramento para o aluno recém-conectado
                    await escritor.WriteLineAsync("TIRAR_FOTO");

                    // Se o professor já estiver transmitindo a tela, força o novo aluno a abrir a janela de projeção
                    if (telaSendoTransmitida)
                    {
                        string canalTransmissao = GerarNomeCanalTransmissao();
                        await escritor.WriteLineAsync($"ABRIR_PROJECAO|{canalTransmissao}");
                    }

                    // Passa o controle da escuta do cliente conectado para uma thread assíncrona dedicada
                    EscutarAlunoEspecifico(clienteAluno, escritor);
                }
            }
            catch { }
        }

        // Escuta de forma contínua e assíncrona todas as mensagens que um aluno específico envia para o professor.
        private async void EscutarAlunoEspecifico(TcpClient cliente, StreamWriter escritor)
        {
            string nomePcDesteAluno = "";
            try
            {
                StreamReader leitor = new StreamReader(cliente.GetStream()); // Canal de leitura de textos vindos deste aluno
                while (true)
                {
                    string msg = await leitor.ReadLineAsync(); // Aguarda uma linha de mensagem de texto chegar
                    if (msg == null) break; // Se a mensagem for nula, o aluno desconectou

                    // CASO A: Mensagem contém o print da tela do aluno em Base64
                    if (msg.StartsWith("IMG|"))
                    {
                        string[] partes = msg.Split('|');
                        nomePcDesteAluno = partes[1].ToUpper(); // Extrai o hostname do aluno
                        string base64 = partes[2]; // Extrai a imagem convertida em string de texto longo

                        // SEGURANÇA DA CATRACA
                        // Se o hostname do computador NÃO fizer parte da lista autorizada para este laboratório
                        //ejeta o intruso
                        if (!maquinasDestaSala.Contains(nomePcDesteAluno))
                        {
                            cliente.Close();
                            return;
                        }

                        // Sobrescreve/Insere a conexão ativa deste computador no dicionário mapeado
                        alunosMapeados[nomePcDesteAluno] = escritor;
                        
                        // Atualiza as miniaturas visuais do painel (dashboard)
                        AtualizarDashboard(nomePcDesteAluno, base64);
                    }
                    // CASO B: Mensagem contém o arquivo de tarefa que o aluno enviou
                    else if (msg.StartsWith("ATIVIDADE|"))
                    {
                        try
                        {
                            string[] partes = msg.Split('|');
                            string nomeArquivoOriginal = partes[1]; // Ex: "exercicio1.txt"
                            string base64Arquivo = partes[2]; // O conteúdo do arquivo codificado em texto
                            
                            if (!string.IsNullOrEmpty(pastaDestinoAtividades))
                            {
                                byte[] arquivoBytes = Convert.FromBase64String(base64Arquivo); // Converte o texto de volta para binário original
                                // Monta o nome do arquivo final salvando com o prefixo do nome do computador do aluno para organização
                                string caminhoCompleto = Path.Combine(pastaDestinoAtividades, $"{nomePcDesteAluno}_{nomeArquivoOriginal}");
                                await File.WriteAllBytesAsync(caminhoCompleto, arquivoBytes); // Salva fisicamente o arquivo no HD do professor
                            }
                        }
                        catch { }
                    }
                }
            }
            catch { }
            finally
            {
                // Se o laço de repetição quebrar, significa que o computador do aluno caiu ou foi desligado
                if (!string.IsNullOrEmpty(nomePcDesteAluno))
                {
                    MarcarComoOffline(nomePcDesteAluno); // Desenha a tela vermelha de "OFFLINE" no painel do professor
                    alunosMapeados.Remove(nomePcDesteAluno); // Limpa o computador do dicionário de canais ativos
                }
            }
        }

        // A HUD COM BOTÃO DIREITO
        // Atualiza ou cria dinamicamente o quadro visual (Panel + PictureBox + Label)
        // de monitoramento de cada aluno na interface gráfica.
        private void AtualizarDashboard(string nomePc, string base64)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            
            // Invoke é obrigatório no Windows Forms quando uma Thread de Rede de segundo plano
            // tenta mexer em elementos visuais da tela principal
            this.Invoke((MethodInvoker)delegate
            {
                byte[] imgBytes = Convert.FromBase64String(base64); // Converte a string base64 de volta para vetor de bytes
                using (MemoryStream ms = new MemoryStream(imgBytes))
                {
                    Image printAluno = Image.FromStream(ms); // Transforma os bytes em um objeto de imagem utilizável
                    Panel boxPc = (Panel)painelTelas.Controls["BOX_" + nomePc]; // Procura se o painel deste PC já existe na tela

                    // Se for a primeira vez que o aluno se conecta, cria o seu bloco visual do zero de forma dinâmica
                    if (boxPc == null)
                    {
                        // Cria o container do quadro (Box do Computador)
                        boxPc = new Panel() { Name = "BOX_" + nomePc, Size = new Size(260, 180), Margin = new Padding(10), BorderStyle = BorderStyle.FixedSingle };
                        
                        // Cria a tela miniatura onde o print será exibido
                        PictureBox pic = new PictureBox() { Name = "PIC_" + nomePc, Size = new Size(256, 144), Location = new Point(2, 2), SizeMode = PictureBoxSizeMode.Zoom };

                        // Cria o texto inferior com o nome do computador do aluno
                        Label lbl = new Label()
                        {
                            Text = nomePc,
                            Location = new Point(2, 148),
                            AutoSize = false,
                            Size = new Size(256, 25),
                            Font = new Font("Segoe UI", 11, FontStyle.Bold),
                            ForeColor = Color.White,
                            TextAlign = ContentAlignment.MiddleCenter
                        };

                        // MENU DE CLIQUE DIREITO (ContextMenuStrip) 
                        // Cria dinamicamente as ações do professor focadas apenas no aluno selecionado
                        ContextMenuStrip menuDireito = new ContextMenuStrip();
                        menuDireito.Items.Add("Bloquear APENAS esta máquina", null, (s, e) => EnviarComandoIndividual(nomePc, "BLOQUEAR"));
                        menuDireito.Items.Add("Desbloquear APENAS esta máquina", null, (s, e) => EnviarComandoIndividual(nomePc, "DESBLOQUEAR"));
                        menuDireito.Items.Add("-"); // Linha separadora do menu
                        menuDireito.Items.Add("Enviar Arquivo para esta máquina", null, (s, e) => EscolherEEnviarArquivoIndividual(nomePc));
                        menuDireito.Items.Add("Recolher Atividade DESTA máquina", null, (s, e) => SolicitarAtividadeIndividual(nomePc));

                        // Atribui o menu de clique direito tanto ao quadro quanto à imagem
                        boxPc.ContextMenuStrip = menuDireito;
                        pic.ContextMenuStrip = menuDireito;
                        
                        // Agrupa os elementos dentro do painel container
                        boxPc.Controls.Add(pic);
                        boxPc.Controls.Add(lbl);
                        
                        // Adiciona o quadro completo ao FlowLayoutPanel da tela principal
                        painelTelas.Controls.Add(boxPc);
                    }
                    
                    // Substitui a imagem antiga do print pela nova atualizada e libera a memória da imagem anterior
                    PictureBox p = (PictureBox)boxPc.Controls["PIC_" + nomePc];
                    if (p.Image != null) p.Image.Dispose();
                    p.Image = new Bitmap(printAluno);
                }
            });
        }

        /// Caso o computador de um aluno perca a conexão
        //substitui o seu print em tempo real por um fundo preto escrito "OFFLINE" em vermelho.
        private void MarcarComoOffline(string nomePc)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            this.Invoke((MethodInvoker)delegate
            {
                Panel boxPc = (Panel)painelTelas.Controls["BOX_" + nomePc];
                if (boxPc != null)
                {
                    PictureBox p = (PictureBox)boxPc.Controls["PIC_" + nomePc];
                    Bitmap telaOffline = new Bitmap(256, 144); // Cria uma imagem em branco temporária
                    
                    // Desenha programaticamente usando GDI+ o aviso na miniatura
                    using (Graphics g = Graphics.FromImage(telaOffline))
                    {
                        g.Clear(Color.Black); // Pinta o fundo de preto
                        using (Font fonte = new Font("Arial", 22, FontStyle.Bold))
                        using (SolidBrush pincel = new SolidBrush(Color.Red))
                        {
                            g.DrawString("OFFLINE", fonte, pincel, new PointF(45, 50)); // Desenha a palavra centralizada
                        }
                    }
                    if (p.Image != null) p.Image.Dispose(); // Limpa a imagem antiga da memória RAM
                    p.Image = telaOffline; // Renderiza o quadro de offline
                }
            });
        }

        // FUNÇÕES DE COMUNICAÇÃO GERAL E INDIVIDUAL
        /// Varre todos os canais de conexões TCP abertas e envia uma string de comando de texto de forma assíncrona.
        private async void EnviarComandoParaTodos(string comando)
        {
            // Cria uma cópia da lista de computadores conectados para evitar erros de concorrência
            // se alguém cair durante a transmissão do laço loop
            var listaCopia = new List<StreamWriter>(alunosConectados);
            foreach (var aluno in listaCopia)
            {
                try { await aluno.WriteLineAsync(comando); }
                catch 
                { 
                    // Se o envio falhar, o aluno "morreu"; remove-o da lista mestre
                    alunosConectados.Remove(aluno); 
                }
            }
        }

        // Procura no dicionário de mapeamento o canal exclusivo daquele Hostname específico e 
        //envia o comando apenas para ele.
        private async void EnviarComandoIndividual(string nomePc, string comando)
        {
            if (alunosMapeados.ContainsKey(nomePc))
            {
                try { await alunosMapeados[nomePc].WriteLineAsync(comando); }
                catch { }
            }
        }

        // Seleciona um arquivo do computador do professor e faz o upload em massa em Base64
        // para todas as máquinas do laboratório.
        // Abre o explorador do Windows para o professor escolher um arquivo e o envia para todos os alunos conectados.
        private void EscolherEEnviarArquivo()
        {
            // Instancia a janela padrão de seleção de arquivos do Windows
            OpenFileDialog janelaArquivos = new OpenFileDialog();
            janelaArquivos.Title = "Escolha o material da aula (PDF, Word, etc)";

            // Só continua a execução se o professor realmente selecionou um arquivo e clicou em "Abrir" (OK)
            if (janelaArquivos.ShowDialog() == DialogResult.OK)
            {
                // --- INÍCIO DA TRAVA DE SEGURANÇA ---
                // Lê as propriedades do arquivo escolhido, como o peso (tamanho) dele
                FileInfo infoArquivo = new FileInfo(janelaArquivos.FileName);

                // Limitamos em 50MB para não congestionar a rede do laboratório com envios simultâneos muito pesados
                long limiteMB = 50;
                long limiteBytes = limiteMB * 1024 * 1024; // O sistema mede em Bytes, então fazemos a conversão matemática

                // Se o arquivo for maior que 50MB, o sistema barra o envio na mesma hora
                if (infoArquivo.Length > limiteBytes)
                {
                    // Calcula o tamanho real em MB só para exibir uma mensagem mais amigável ao professor
                    long tamanhoRealMB = infoArquivo.Length / 1024 / 1024;
                    MessageBox.Show($"O arquivo selecionado é muito grande para a rede do laboratório!\n\n" +
                                    $"Tamanho do arquivo: {tamanhoRealMB} MB\n" +
                                    $"Limite permitido: {limiteMB} MB\n\n" +
                                    $"O tamanho do arquivo excede o limite permitido. Compacte-o ou selecione outro menor.",
                                    "Ação Bloqueada - Limite Excedido",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                    // Interrompe a função imediatamente. O código não passa daqui se o limite for quebrado!
                    return;
                }
                // --- FIM DA TRAVA DE SEGURANÇA ---

                // Monta a estrutura da mensagem que vai viajar pela rede. 
                // Usamos o caractere '|' (pipe) como separador para facilitar a quebra do texto lá no app do aluno.
                // O formato final fica: ARQUIVO|Nome_do_Arquivo.pdf|Conteudo_do_arquivo_em_texto_Base64
                // Nota: O 'Convert.ToBase64String' transforma o arquivo físico em um texto gigante para viajar em segurança pela rede
                string pacote = $"ARQUIVO|{Path.GetFileName(janelaArquivos.FileName)}|{Convert.ToBase64String(File.ReadAllBytes(janelaArquivos.FileName))}";

                // Descarrega o pacote pronto na rede para todos os computadores que estão escutando
                EnviarComandoParaTodos(pacote);
                MessageBox.Show("Arquivo enviado para todas as máquinas!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Faz praticamente a mesma coisa que a função acima, mas direciona o arquivo SOMENTE para a máquina de um aluno específico.
        private void EscolherEEnviarArquivoIndividual(string nomePc)
        {
            OpenFileDialog janela = new OpenFileDialog();
            // Personaliza o título da janela para o professor ter certeza absoluta de para quem está mandando
            janela.Title = $"Enviar arquivo SOMENTE para {nomePc}";

            // Só avança se um arquivo foi escolhido com sucesso
            if (janela.ShowDialog() == DialogResult.OK)
            {
                // --- INÍCIO DA TRAVA DE SEGURANÇA ---
                // A checagem de tamanho se repete aqui. As regras de rede continuam as mesmas para envios individuais!
                FileInfo infoArquivo = new FileInfo(janela.FileName);
                long limiteMB = 50; // Mantém a padronização do limite seguro
                long limiteBytes = limiteMB * 1024 * 1024;

                if (infoArquivo.Length > limiteBytes)
                {
                    long tamanhoRealMB = infoArquivo.Length / 1024 / 1024;
                    MessageBox.Show($"O arquivo selecionado é muito grande para a rede do laboratório!\n\n" +
                                    $"Tamanho do arquivo: {tamanhoRealMB} MB\n" +
                                    $"Limite permitido: {limiteMB} MB\n\n" +
                                    $"O tamanho do arquivo excede o limite permitido. Compacte-o ou selecione outro menor.",
                                    "Ação Bloqueada - Limite Excedido",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                    // Aborta a execução para proteger o sistema
                    return;
                }
                // --- FIM DA TRAVA DE SEGURANÇA ---

                // Empacota o arquivo no mesmo padrão: Comando | Nome | Dados convertidos em texto (Base64)
                string pacote = $"ARQUIVO|{Path.GetFileName(janela.FileName)}|{Convert.ToBase64String(File.ReadAllBytes(janela.FileName))}";

                // Em vez de enviar para todos, usa a função focada no 'nomePc' do aluno alvo
                EnviarComandoIndividual(nomePc, pacote);
                MessageBox.Show($"Arquivo enviado com sucesso para {nomePc}!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        //Evento interceptado quando o aplicativo do professor está fechando
        //Garante o desligamento e limpeza correta de todas as portas sockets da máquina.
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Fecha todos os canais de escrita abertos com os computadores alunos
            foreach (var escritor in alunosConectados)
            {
                try { escritor?.Close(); } catch { }
            }
            alunosConectados.Clear();
            alunosMapeados.Clear();

            //Desliga os serviços de rede e cancela as portas abertas do sistema operacional 
            //(previne erro de porta já em uso ao reabrir o app)
            try { ouvinteUDP?.Close(); } catch { }
            try { servidor?.Stop(); } catch { }
            try { motorTransmissao?.PararTransmissao(); } catch { }

            base.OnFormClosing(e);
        }

        /// Lógica do Botão "Transmitir Tela": Liga/Desliga o streaming de vídeo da tela do professor usando 
        //o protocolo de rede local NDI.
        private void btnTransmitir_Click(object sender, EventArgs e)
        {
            // Se a tela ainda NÃO está sendo transmitida, inicia a transmissão do professor
            if (!telaSendoTransmitida)
            {
                // Monta o nome único do canal NDI usando o laboratório atual.
                // Exemplo: se o professor estiver no LAB1, o canal será "LAB1_PROFESSOR".
                // Isso evita que alunos de outros laboratórios acabem abrindo a transmissão errada.
                string canalTransmissao = GerarNomeCanalTransmissao();

                // Inicia o motor NDI criando a transmissão da tela do professor com um nome exclusivo para este laboratório
                motorTransmissao.IniciarTransmissao(canalTransmissao);

                // Envia para os alunos o comando de abrir a projeção junto com o nome exato do canal NDI.
                // Assim, o AppAluno não procura mais qualquer transmissão com "PROFESSOR",
                // ele procura somente o canal do laboratório em que está conectado.
                EnviarComandoParaTodos($"ABRIR_PROJECAO|{canalTransmissao}");

                // Atualiza o visual do botão para deixar claro que a transmissão está ativa
                btnTransmitir.Text = "🔴 Parar Transmissão";
                btnTransmitir.BackColor = Color.LightCoral;
                telaSendoTransmitida = true;
            }
            // Se a tela já estava sendo transmitida, encerra a transmissão
            else
            {
                // Para o motor NDI e encerra o envio da tela do professor na rede
                motorTransmissao.PararTransmissao();

                // Envia uma ordem para os computadores dos alunos fecharem a tela de projeção
                EnviarComandoParaTodos("FECHAR_PROJECAO");

                // Retorna o botão para o visual padrão, indicando que não há transmissão ativa
                btnTransmitir.Text = "Transmitir Tela";
                btnTransmitir.BackColor = Color.FromArgb(37, 99, 235);
                telaSendoTransmitida = false;
            }
        }
    }
}
