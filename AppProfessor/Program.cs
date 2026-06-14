using System;
using System.Windows.Forms;

namespace AppProfessor
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // O FormLogin agora é uma janela que nunca fecha
            // fica oculto e controla a transição limpa das outras telas
            Application.Run(new FormLogin());
        }
    }
}
