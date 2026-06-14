using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using NewTek;
using NewTek.NDI;

namespace AppProfessor
{
    public class MotorNDI
    {
        // Utilizando o ponteiro que vai para a memória do NDI
        //Um ponteiro é uma variável que guarda o endereço 
        //de memória de onde esse dado realmente está armazenado
        private IntPtr _ndiSenderPtr = IntPtr.Zero;
        private bool _transmitindo = false;
        private Task _tarefaTransmissao;

        public void IniciarTransmissao(string nomeCanal)
        {
            if (_transmitindo) return;

            // Inicializa o protocolo NDI no Windows
            if (!NDIlib.initialize())
            {
                throw new Exception("Falha ao inicializar o NDI. O Runtime está instalado?");
            }

// Traduz a string do C# para a memória do C++ (ANSI)
//Pega o texto do C# (UTF-16, protegido).
// Converte letra por letra para o formato que o NDI entende (ANSI).
// Salva esse novo texto em uma área neutra da memória RAM (fora do controle do C#).
// Devolve o ponteiro (o endereço dessa área neutra) para você entregar ao NDI.
            IntPtr ponteiroNome = Marshal.StringToHGlobalAnsi(nomeCanal);

            // Configura as opções do canal na estrutura raiz
            NDIlib.send_create_t configuracao = new NDIlib.send_create_t()
            {
                p_ndi_name = ponteiroNome,
                clock_video = true,
                clock_audio = false
            };

            // Solicita ao NDI a criação do canal e guarda o endereço de memória
            _ndiSenderPtr = NDIlib.send_create(ref configuracao);

            // Limpa a string da memória para não desperiçar a RAM
            Marshal.FreeHGlobal(ponteiroNome);

            if (_ndiSenderPtr == IntPtr.Zero)
            {
                throw new Exception("Falha ao criar o canal de transmissão na rede.");
            }

            _transmitindo = true;

            //Inicia o loop de captura
            _tarefaTransmissao = Task.Run(() => LoopDeCaptura());
        }

        public void PararTransmissao()
        {
            _transmitindo = false;
            _tarefaTransmissao?.Wait(1000); // Espera o loop terminar

            // Destrói o ponteiro raiz
            if (_ndiSenderPtr != IntPtr.Zero)
            {
                NDIlib.send_destroy(_ndiSenderPtr);
                _ndiSenderPtr = IntPtr.Zero;
            }

            NDIlib.destroy();
        }

        private void LoopDeCaptura()
        {
            // Pega o tamanho da tela principal
            int largura = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Width;
            int altura = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Height;

            // Cria um Bitmap vazio do tamanho da tela
            using (Bitmap frame = new Bitmap(largura, altura, PixelFormat.Format32bppPArgb))
            using (Graphics graficos = Graphics.FromImage(frame))
            {
                while (_transmitindo)
                {
                    // Tira o print da tela
                    graficos.CopyFromScreen(0, 0, 0, 0, frame.Size, CopyPixelOperation.SourceCopy);

                    // Trava a imagem na memória RAM
                    BitmapData bmpData = frame.LockBits(new Rectangle(0, 0, largura, altura), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);

                    // Monta o pacote de vídeo usando a estrutura raiz do protocolo
                    NDIlib.video_frame_v2_t frameNativo = new NDIlib.video_frame_v2_t()
                    {
                        xres = largura,
                        yres = altura,
                        FourCC = NDIlib.FourCC_type_e.FourCC_type_BGRA, // Formato do Windows
                        frame_rate_N = 30000,
                        frame_rate_D = 1000,
                        picture_aspect_ratio = (float)largura / altura,
                        frame_format_type = NDIlib.frame_format_type_e.frame_format_type_progressive,
                        timecode = NDIlib.send_timecode_synthesize,

                        p_data = bmpData.Scan0,
                        line_stride_in_bytes = bmpData.Stride
                    };

                    // Tiro na rede: injeta direto na DLL do NDI
                    NDIlib.send_send_video_v2(_ndiSenderPtr, ref frameNativo);

                    // Destrava a memória para o próximo frame
                    frame.UnlockBits(bmpData);

                    // Pausa para 30 FPS
                    Thread.Sleep(33);
                }
            }
        }
    }
}
