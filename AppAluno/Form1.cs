using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Linq;
using System.Net.NetworkInformation;

namespace AppAluno
{
    // Classe responsável por desativar atalhos do teclado (como Alt+Tab e tecla Windows)
    // para garantir que o aluno não consiga burlar a tela de bloqueio/projeção
    public static class BloqueadorDeTeclado
    {
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_SYSKEYDOWN = 0x0104;

        private static LowLevelKeyboardProc _proc = HookCallback;
        private static IntPtr _hookID = IntPtr.Zero;

        public static void Iniciar()
        {
            // Evita instalar o mesmo bloqueio várias vezes.
            // Isso ajuda quando o professor bloqueia a tela e depois abre a projeção,
            // ou quando algum comando chega repetido pela rede.
            if (_hookID == IntPtr.Zero)
            {
                _hookID = SetHook(_proc);
            }
        }

        public static void Parar()
        {
            // Só tenta remover o bloqueio se ele realmente estiver ativo.
            // Depois zera o ponteiro para permitir ativar novamente depois.
            if (_hookID != IntPtr.Zero)
            {
                UnhookWindowsHookEx(_hookID);
                _hookID = IntPtr.Zero;
            }
        }

        // Intercepta os comandos do teclado em baixo nível antes que o Windows os processe
        private static IntPtr SetHook(LowLevelKeyboardProc proc)
        {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                return SetWindowsHookEx(WH_KEYBOARD_LL, proc, GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && (wParam == (IntPtr)WM_KEYDOWN || wParam == (IntPtr)WM_SYSKEYDOWN))
            {
                int vkCode = Marshal.ReadInt32(lParam);
                Keys tecla = (Keys)vkCode;

                bool altPressionado = (Control.ModifierKeys & Keys.Alt) == Keys.Alt;
                bool ctrlPressionado = (Control.ModifierKeys & Keys.Control) == Keys.Control;

                // Bloqueia combinações de teclas específicas que tirariam o aluno da tela de foco
                if (
                    tecla == Keys.LWin || tecla == Keys.RWin ||
                    (tecla == Keys.Tab && altPressionado) ||
                    (tecla == Keys.Escape && altPressionado) ||
                    (tecla == Keys.Escape && ctrlPressionado) ||
                    (tecla == Keys.F4 && altPressionado)
                   )
                {
                    // Retornar 1 diz ao Windows: "Eu já lidei com isso, ignore a tecla"
                    return (IntPtr)1;
                }
            }

            // Se não for uma tecla proibida, deixa passar para o sistema normalmente
            return CallNextHookEx(_hookID, nCode, wParam, lParam);
        }

        [DllImport("user32.dll")]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetModuleHandle(string lpModuleName);
    }

    // Tela principal que roda no computador do aluno.
    // Ela age em segundo plano, escutando e executando as ordens do professor.
    public partial class Form1 : Form
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        private TcpClient cliente;
        private StreamReader leitor;
        private StreamWriter escritor;

        private TelaBloqueio telaPreta;
        private TelaAtividade telaPopupAtividade;

        // Guarda a tela de projeção aberta.
        // Isso evita abrir várias janelas caso o professor clique em transmitir mais de uma vez.
        private FormProjecao telaProjecao;

        public Form1()
        {
            MatarProcessosAntigos();
            SetProcessDPIAware();

            InitializeComponent();

            // Oculta o aplicativo da barra de tarefas para rodar de forma invisível ao aluno
            this.ShowInTaskbar = false;

            IniciarComWindows();
            ConectarNoProfessor();
        }

        // Percorre os processos abertos no computador e encerra qualquer versão antiga ou duplicada deste programa
        private void MatarProcessosAntigos()
        {
            Process processoAtual = Process.GetCurrentProcess();
            Process[] processos = Process.GetProcessesByName(processoAtual.ProcessName);

            foreach (Process p in processos)
            {
                if (p.Id != processoAtual.Id)
                {
                    try
                    {
                        p.Kill();
                        p.WaitForExit();
                    }
                    catch
                    {
                        // Se não conseguir encerrar algum processo antigo, apenas ignora.
                    }
                }
            }
        }

        // Adiciona o aplicativo no registro do Windows para abrir automaticamente quando o aluno ligar o computador
        private void IniciarComWindows()
        {
            try
            {
                using (RegistryKey registro = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true))
                {
                    registro?.SetValue("ControlLabAluno", Application.ExecutablePath);
                }
            }
            catch
            {
                // Se não conseguir registrar a inicialização automática, o sistema continua funcionando normalmente.
            }
        }

        // Impede que a tela principal "pisque" ou apareça brevemente ao iniciar o programa
        protected override void SetVisibleCore(bool value)
        {
            if (!this.IsHandleCreated)
            {
                CreateHandle();
            }

            base.SetVisibleCore(false);
        }

        // Retorna o nome da máquina no padrão usado pelo banco/professor
        private string ObterNomePc()
        {
            return Environment.MachineName.Trim().ToUpper();
        }

        // Busca o MAC Address principal da máquina.
        // Esse MAC será enviado ao professor para ele validar se este computador pertence ao laboratório atual.
        private string ObterMacPrincipal()
        {
            try
            {
                var placas = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(nic =>
                        nic.OperationalStatus == OperationalStatus.Up &&
                        nic.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                        nic.NetworkInterfaceType != NetworkInterfaceType.Tunnel
                    )
                    .OrderBy(nic =>
                        nic.NetworkInterfaceType == NetworkInterfaceType.Ethernet ||
                        nic.NetworkInterfaceType == NetworkInterfaceType.Wireless80211
                            ? 0
                            : 1
                    );

                foreach (var nic in placas)
                {
                    byte[] macBytes = nic.GetPhysicalAddress().GetAddressBytes();

                    if (macBytes.Length > 0)
                    {
                        return string.Join(":", macBytes.Select(b => b.ToString("X2")));
                    }
                }
            }
            catch
            {
                // Se não conseguir identificar o MAC, retorna DESCONHECIDO.
                // Nesse caso, o professor ainda pode tentar validar pelo hostname como plano B.
            }

            return "DESCONHECIDO";
        }

        // Procura a máquina do professor na rede disparando uma mensagem de descoberta via UDP.
        // Agora o aluno não pergunta mais de forma genérica.
        // Ele se identifica com Nome do PC e MAC para o professor decidir se deve responder ou ignorar.
        private async Task<string> DescobrirIpDoProfessor()
        {
            try
            {
                using (UdpClient udp = new UdpClient())
                {
                    udp.EnableBroadcast = true;

                    string nomePC = ObterNomePc();
                    string mac = ObterMacPrincipal();

                    // Protocolo de descoberta:
                    // QUEM_E_O_PROFESSOR|NOME_DO_PC|MAC_ADDRESS
                    //
                    // Exemplo:
                    // QUEM_E_O_PROFESSOR|LAB1-PC03|AA:BB:CC:DD:EE:FF
                    //
                    // Com isso, apenas o professor do laboratório onde essa máquina está cadastrada responde.
                    string mensagemDescoberta = $"QUEM_E_O_PROFESSOR|{nomePC}|{mac}";

                    byte[] grito = Encoding.UTF8.GetBytes(mensagemDescoberta);

                    await udp.SendAsync(grito, grito.Length, new IPEndPoint(IPAddress.Broadcast, 5001));

                    // Aguarda até 2 segundos por uma resposta do professor correto
                    var tarefaReceber = udp.ReceiveAsync();

                    if (await Task.WhenAny(tarefaReceber, Task.Delay(2000)) == tarefaReceber)
                    {
                        var resultado = tarefaReceber.Result;
                        string resposta = Encoding.UTF8.GetString(resultado.Buffer);

                        if (resposta == "SOU_O_PROFESSOR")
                        {
                            string ipEncontrado = resultado.RemoteEndPoint.Address.ToString();

                            // Envia novamente os dados da máquina para a tela de captura/controle do professor.
                            // É um reforço útil para cadastro e diagnóstico, mas a descoberta principal já usa Nome + MAC.
                            EnviarDadosParaCaptura(ipEncontrado);

                            return ipEncontrado;
                        }
                    }
                }
            }
            catch
            {
                // Se falhar a descoberta, retorna null e o loop tentará novamente depois.
            }

            return null;
        }

        // Fica em um ciclo contínuo tentando estabelecer e manter a conexão com o professor
        private async void ConectarNoProfessor()
        {
            while (true)
            {
                try
                {
                    string ipDoProfessor = await DescobrirIpDoProfessor();

                    if (string.IsNullOrEmpty(ipDoProfessor))
                    {
                        await Task.Delay(3000);
                        continue;
                    }

                    cliente = new TcpClient();
                    await cliente.ConnectAsync(ipDoProfessor, 5000);

                    leitor = new StreamReader(cliente.GetStream());
                    escritor = new StreamWriter(cliente.GetStream()) { AutoFlush = true };

                    // O sistema fica parado aqui escutando tudo o que o professor mandar.
                    // Se o professor fechar o app ou a rede cair, o ReadLineAsync retorna erro ou null,
                    // e o fluxo cai no catch/finally para limpar a conexão e tentar novamente.
                    await EscutarComandos();
                }
                catch
                {
                    // A conexão caiu, o professor fechou o sistema ou a rede falhou.
                    // O aluno não exibe erro; apenas tenta reconectar depois.
                }
                finally
                {
                    // Limpa e encerra as conexões antigas.
                    // Isso é importante para evitar conexões presas na rede.
                    cliente?.Close();
                    leitor?.Dispose();
                    escritor?.Dispose();

                    cliente = null;
                    leitor = null;
                    escritor = null;
                }

                // Aguarda 3 segundos antes de recomeçar a busca para não sobrecarregar a rede do laboratório
                await Task.Delay(3000);
            }
        }

        // Fica lendo as mensagens enviadas pelo professor e reage de acordo com cada comando
        private async Task EscutarComandos()
        {
            while (true)
            {
                string comando = await leitor.ReadLineAsync();

                if (comando == null)
                {
                    throw new Exception("O Professor desconectou.");
                }

                if (comando == "BLOQUEAR")
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        if (telaPreta == null || telaPreta.IsDisposed)
                        {
                            BloqueadorDeTeclado.Iniciar();

                            telaPreta = new TelaBloqueio();
                            telaPreta.Show();
                        }
                    });
                }
                else if (comando == "DESBLOQUEAR")
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        if (telaPreta != null && !telaPreta.IsDisposed)
                        {
                            BloqueadorDeTeclado.Parar();
                            Cursor.Show();

                            telaPreta.professorLiberou = true;
                            telaPreta.Close();
                            telaPreta = null;
                        }
                    });
                }
                else if (comando == "PEDIR_ATIVIDADE")
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        if (telaPopupAtividade == null || telaPopupAtividade.IsDisposed)
                        {
                            telaPopupAtividade = new TelaAtividade(escritor);

                            telaPopupAtividade.FormClosed += (s, e) =>
                            {
                                telaPopupAtividade = null;
                            };

                            telaPopupAtividade.Show();
                        }
                    });
                }
                else if (comando.StartsWith("ARQUIVO|"))
                {
                    try
                    {
                        string[] partes = comando.Split(new char[] { '|' }, 3);

                        if (partes.Length < 3)
                        {
                            continue;
                        }

                        string nomeArquivo = partes[1];
                        string conteudoBase64 = partes[2];

                        byte[] bytesDoArquivo = Convert.FromBase64String(conteudoBase64);

                        string caminhoDesktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                        string caminhoCompleto = Path.Combine(caminhoDesktop, nomeArquivo);

                        File.WriteAllBytes(caminhoCompleto, bytesDoArquivo);
                    }
                    catch
                    {
                        // Se falhar ao receber/salvar o arquivo, ignora para não derrubar o cliente.
                    }
                }
                else if (comando == "TIRAR_FOTO")
                {
                    try
                    {
                        string base64 = CapturarTelaEComprimir();
                        string nomePc = ObterNomePc();

                        await escritor.WriteLineAsync($"IMG|{nomePc}|{base64}");
                    }
                    catch
                    {
                        // Se não conseguir capturar ou enviar a tela, ignora esta tentativa.
                    }
                }
                else if (comando.StartsWith("ABRIR_PROJECAO|"))
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        // Protocolo obrigatório da projeção:
                        // ABRIR_PROJECAO|NOME_DO_CANAL_NDI
                        //
                        // Exemplo:
                        // ABRIR_PROJECAO|LAB1_PROFESSOR
                        //
                        // Assim o aluno não procura qualquer transmissão com "PROFESSOR".
                        // Ele procura somente o canal exato enviado pelo professor do laboratório correto.
                        string[] partes = comando.Split(new char[] { '|' }, 2);

                        if (partes.Length < 2 || string.IsNullOrWhiteSpace(partes[1]))
                        {
                            return;
                        }

                        string canalTransmissao = partes[1].Trim();

                        AbrirTelaProjecao(canalTransmissao);
                    });
                }
                else if (comando == "FECHAR_PROJECAO")
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        FecharTelaProjecao();
                    });
                }
            }
        }

        // Abre a tela de projeção do professor no computador do aluno
        private void AbrirTelaProjecao(string canalTransmissao)
        {
            // Se já existir uma projeção aberta, fecha antes de abrir outra.
            // Isso evita duas transmissões sobrepostas no aluno.
            if (telaProjecao != null && !telaProjecao.IsDisposed)
            {
                telaProjecao.Close();
            }

            // Abre a tela de vídeo já informando qual canal NDI deve ser procurado.
            // Exemplo: LAB1_PROFESSOR, LAB2_PROFESSOR, LAB3_PROFESSOR...
            telaProjecao = new FormProjecao(canalTransmissao);

            // Quando a janela fechar, limpamos a variável.
            // Assim o sistema sabe que não existe mais projeção aberta.
            telaProjecao.FormClosed += (s, e) =>
            {
                telaProjecao = null;
            };

            telaProjecao.Show();
        }

        // Fecha a tela de projeção, caso ela esteja aberta
        private void FecharTelaProjecao()
        {
            if (telaProjecao != null && !telaProjecao.IsDisposed)
            {
                telaProjecao.Close();
                telaProjecao = null;
            }
            else
            {
                // Plano B: caso a referência tenha se perdido, tenta localizar pelo nome do formulário.
                Form formAberto = Application.OpenForms["FormProjecao"];

                if (formAberto != null && !formAberto.IsDisposed)
                {
                    formAberto.Close();
                }
            }
        }

        // Tira um print da tela do aluno e gera uma miniatura para enviar ao professor
        private string CapturarTelaEComprimir()
        {
            Rectangle limites = SystemInformation.VirtualScreen;

            using (Bitmap printInteiro = new Bitmap(limites.Width, limites.Height))
            {
                using (Graphics g = Graphics.FromImage(printInteiro))
                {
                    g.CopyFromScreen(limites.X, limites.Y, 0, 0, limites.Size);
                }

                // Reduz as dimensões do print para não sobrecarregar a rede do laboratório
                int larguraThumb = 256;
                int alturaThumb = 144;

                using (Bitmap miniatura = new Bitmap(printInteiro, new Size(larguraThumb, alturaThumb)))
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        miniatura.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                        return Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
        }

        // Informa ao painel do professor os dados básicos desta máquina: Nome e MAC Address
        private async void EnviarDadosParaCaptura(string ipAdmin)
        {
            try
            {
                using (UdpClient udp = new UdpClient())
                {
                    string nomePC = ObterNomePc();
                    string mac = ObterMacPrincipal();

                    byte[] dados = Encoding.UTF8.GetBytes($"CAPTURA|{nomePC}|{mac}");

                    await udp.SendAsync(
                        dados,
                        dados.Length,
                        new IPEndPoint(IPAddress.Parse(ipAdmin), 5001)
                    );
                }
            }
            catch
            {
                // Ignora falhas temporárias de envio.
                // Se a rede oscilar, o aluno tentará se comunicar novamente depois.
            }
        }
    }
}