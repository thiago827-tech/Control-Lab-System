using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using NewTek;
using NewTek.NDI;

namespace AppAluno
{
    public partial class FormProjecao : Form
    {
        // Usamos ponteiros nativos para trabalhar diretamente com a biblioteca NDI
        private IntPtr _ndiFinderPtr = IntPtr.Zero;
        private IntPtr _ndiReceiverPtr = IntPtr.Zero;

        private bool _escutando = false;
        private Task _tarefaRecepcao;

        // Guarda o nome exato do canal NDI que este aluno deve procurar.
        // Antes ele procurava qualquer fonte com "PROFESSOR", o que poderia misturar laboratórios.
        // Agora ele recebe algo específico, como "LAB1_PROFESSOR", "LAB2_PROFESSOR" ou "LAB3_PROFESSOR".
        private readonly string _nomeCanalProfessor;

        // Construtor principal: recebe do Form1 o canal exato enviado pelo AppProfessor
        public FormProjecao(string nomeCanalProfessor)
        {
            InitializeComponent();

            // Se por algum motivo vier vazio, mantemos "PROFESSOR" como plano B.
            // Mas no funcionamento correto, o professor sempre envia o canal completo do laboratório.
            _nomeCanalProfessor = string.IsNullOrWhiteSpace(nomeCanalProfessor)
                ? "PROFESSOR"
                : nomeCanalProfessor.Trim().ToUpper();

            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;

            BloqueadorDeTeclado.Iniciar();

            this.Load += (s, e) => IniciarSintonizador();

            this.FormClosing += (s, e) =>
            {
                BloqueadorDeTeclado.Parar();
                PararSintonizador();
            };
        }

        // Construtor vazio mantido para compatibilidade com o Designer do Windows Forms
        // e também para testes manuais, caso você queira abrir a tela sem passar canal.
        public FormProjecao() : this("PROFESSOR")
        {
        }

        private void IniciarSintonizador()
        {
            if (!NDIlib.initialize()) return;

            // Cria o buscador de fontes NDI disponíveis na rede
            NDIlib.find_create_t findConfig = new NDIlib.find_create_t();
            _ndiFinderPtr = NDIlib.find_create_v2(ref findConfig);

            _escutando = true;

            _tarefaRecepcao = Task.Run(() => LoopDeRecepcao());
        }

        private void LoopDeRecepcao()
        {
            IntPtr ponteiroFonte = IntPtr.Zero;

            // Fica procurando na rede uma fonte NDI com o nome exato do canal enviado pelo professor.
            // Exemplo: se o aluno recebeu "LAB1_PROFESSOR", ele ignora "LAB2_PROFESSOR" e "LAB3_PROFESSOR".
            while (_escutando && ponteiroFonte == IntPtr.Zero)
            {
                uint numFontes = 0;
                IntPtr fontesPtr = NDIlib.find_get_current_sources(_ndiFinderPtr, ref numFontes);

                if (numFontes > 0 && fontesPtr != IntPtr.Zero)
                {
                    int tamanhoStruct = Marshal.SizeOf(typeof(NDIlib.source_t));

                    for (int i = 0; i < numFontes; i++)
                    {
                        IntPtr itemPtr = new IntPtr(fontesPtr.ToInt64() + (i * tamanhoStruct));
                        NDIlib.source_t fonte = (NDIlib.source_t)Marshal.PtrToStructure(itemPtr, typeof(NDIlib.source_t));

                        string nomeFonte = Marshal.PtrToStringAnsi(fonte.p_ndi_name);

                        // Aqui está a correção principal:
                        // antes aceitava qualquer fonte que tivesse "PROFESSOR".
                        // agora só aceita a fonte que contém o nome do laboratório atual.
                        if (nomeFonte != null && nomeFonte.ToUpper().Contains(_nomeCanalProfessor))
                        {
                            ponteiroFonte = itemPtr;
                            break;
                        }
                    }
                }

                // Se ainda não achou o professor certo, espera meio segundo e tenta de novo
                if (ponteiroFonte == IntPtr.Zero)
                {
                    Thread.Sleep(500);
                }
            }

            if (!_escutando || ponteiroFonte == IntPtr.Zero) return;

            // Cria o receptor de vídeo conectado exatamente na fonte NDI escolhida
            NDIlib.source_t fonteEscolhida = (NDIlib.source_t)Marshal.PtrToStructure(ponteiroFonte, typeof(NDIlib.source_t));

            NDIlib.recv_create_v3_t recvConfig = new NDIlib.recv_create_v3_t()
            {
                source_to_connect_to = fonteEscolhida,
                color_format = NDIlib.recv_color_format_e.recv_color_format_BGRX_BGRA,

                // Mantém a melhor qualidade possível para a projeção da tela do professor
                bandwidth = NDIlib.recv_bandwidth_e.recv_bandwidth_highest,
                allow_video_fields = false
            };

            _ndiReceiverPtr = NDIlib.recv_create_v3(ref recvConfig);

            if (_ndiReceiverPtr == IntPtr.Zero) return;

            // Loop que recebe os frames de vídeo e desenha na tela do aluno
            while (_escutando)
            {
                NDIlib.video_frame_v2_t videoFrame = new NDIlib.video_frame_v2_t();
                NDIlib.audio_frame_v2_t audioFrame = new NDIlib.audio_frame_v2_t();
                NDIlib.metadata_frame_t metadataFrame = new NDIlib.metadata_frame_t();

                NDIlib.frame_type_e tipo = NDIlib.recv_capture_v2(
                    _ndiReceiverPtr,
                    ref videoFrame,
                    ref audioFrame,
                    ref metadataFrame,
                    1000
                );

                if (tipo == NDIlib.frame_type_e.frame_type_video && videoFrame.p_data != IntPtr.Zero)
                {
                    try
                    {
                        // Converte o frame recebido pela rede em imagem para exibir no PictureBox
                        using (Bitmap bitmapDoFrame = new Bitmap(
                            videoFrame.xres,
                            videoFrame.yres,
                            videoFrame.line_stride_in_bytes,
                            PixelFormat.Format32bppArgb,
                            videoFrame.p_data))
                        {
                            Bitmap frameParaDesenhar = new Bitmap(bitmapDoFrame);

                            AtualizarImagemNaTela(frameParaDesenhar);
                        }
                    }
                    finally
                    {
                        // Libera o frame recebido pelo NDI para não acumular memória no computador do aluno
                        NDIlib.recv_free_video_v2(_ndiReceiverPtr, ref videoFrame);
                    }
                }
            }
        }

        private void AtualizarImagemNaTela(Bitmap frameParaDesenhar)
        {
            if (this.IsDisposed || picTela.IsDisposed)
            {
                frameParaDesenhar.Dispose();
                return;
            }

            if (picTela.InvokeRequired)
            {
                picTela.Invoke(new Action(() =>
                {
                    if (this.IsDisposed || picTela.IsDisposed)
                    {
                        frameParaDesenhar.Dispose();
                        return;
                    }

                    picTela.Image?.Dispose();
                    picTela.Image = frameParaDesenhar;
                }));
            }
            else
            {
                picTela.Image?.Dispose();
                picTela.Image = frameParaDesenhar;
            }
        }

        private void PararSintonizador()
        {
            _escutando = false;

            // Aguarda a thread de recepção finalizar para evitar erro ao fechar a tela
            if (_tarefaRecepcao != null)
            {
                _tarefaRecepcao.Wait(1000);
                _tarefaRecepcao = null;
            }

            // Encerra o receptor NDI
            if (_ndiReceiverPtr != IntPtr.Zero)
            {
                NDIlib.recv_destroy(_ndiReceiverPtr);
                _ndiReceiverPtr = IntPtr.Zero;
            }

            // Encerra o buscador de fontes NDI
            if (_ndiFinderPtr != IntPtr.Zero)
            {
                NDIlib.find_destroy(_ndiFinderPtr);
                _ndiFinderPtr = IntPtr.Zero;
            }

            // Não chame NDIlib.destroy() aqui.
            // Essa biblioteca é global, então o ideal é destruir somente quando o programa aluno for fechar de vez.
        }

        // Atalho de teste: permite fechar a projeção com ESC durante desenvolvimento
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}