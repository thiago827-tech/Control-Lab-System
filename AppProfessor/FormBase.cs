using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AppProfessor
{
    public partial class FormBase : Form
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        public FormBase()
        {
            InitializeComponent();

            // Garante que o texto se auto-ajuste
            if (Titulo != null)
            {
                Titulo.AutoSize = true;

                // Recalcula o centro sempre que a palavra mudar de tamanho
                Titulo.SizeChanged += (s, e) => CentralizarTitulo();
            }

            if (Cabecalho != null)
            {
                // Recalcula o centro sempre que a tela esticar ou encolher
                Cabecalho.Resize += (s, e) => CentralizarTitulo();

                //Permite arrastar a tela clicando no fundo escuro do cabeçalho
                Cabecalho.MouseDown += Titulo_MouseDown;
            }
        }

        protected void CentralizarTitulo()
        {
            if (Titulo != null && Cabecalho != null)
            {
                // cálculo original + solução contra falhas de renderização
                int centroX = (Cabecalho.Width - Titulo.Width) / 2;
                int centroY = (Cabecalho.Height - Titulo.Height) / 2;
                Titulo.Location = new Point(centroX, centroY);
            }
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_NCHITTEST = 0x84;
            const int resizeArea = 10;
            base.WndProc(ref m);

            if (this.WindowState == FormWindowState.Normal && m.Msg == WM_NCHITTEST)
            {
                Point telaPoint = new Point(m.LParam.ToInt32());
                Point clientePoint = this.PointToClient(telaPoint);

                if (clientePoint.Y <= resizeArea)
                {
                    if (clientePoint.X <= resizeArea) m.Result = (IntPtr)13;
                    else if (clientePoint.X >= this.ClientSize.Width - resizeArea) m.Result = (IntPtr)14;
                    else m.Result = (IntPtr)12;
                }
                else if (clientePoint.Y >= this.ClientSize.Height - resizeArea)
                {
                    if (clientePoint.X <= resizeArea) m.Result = (IntPtr)16;
                    else if (clientePoint.X >= this.ClientSize.Width - resizeArea) m.Result = (IntPtr)17;
                    else m.Result = (IntPtr)15;
                }
                else if (clientePoint.X <= resizeArea) m.Result = (IntPtr)10;
                else if (clientePoint.X >= this.ClientSize.Width - resizeArea) m.Result = (IntPtr)11;
            }
        }

        protected void Fechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected void Minimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        protected void btnMaximizar_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
                btnMaximizar.Text = "🗖";
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
                btnMaximizar.Text = "🗗";
            }
        }

        protected void Titulo_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
    }
}
