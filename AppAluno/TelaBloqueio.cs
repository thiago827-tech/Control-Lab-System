using System;
using System.Windows.Forms;

namespace AppAluno
{
    public partial class TelaBloqueio : Form
    {
        public bool professorLiberou = false;

        public TelaBloqueio()
        {
            InitializeComponent();

            this.TopMost = true;
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            Cursor.Hide();


            //Impede o uso dos comandos Alt + Tab e Win + Tab
            
            System.Windows.Forms.Timer timerForcaBruta = new System.Windows.Forms.Timer();
            timerForcaBruta.Interval = 100; // Roda a cada 100 milissegundos
            timerForcaBruta.Tick += (s, e) =>
            {
                this.TopMost = true; // Garante sobreposição sobre outros aplicativos
                this.Activate();     // Puxa o foco do teclado de volta pra tela preta
                this.BringToFront(); // Traz a tela pra frente se ele tentar criar área nova
            };
            timerForcaBruta.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (professorLiberou == false)
            {
                e.Cancel = true;
            }
        }
    }
}
