using System;
using System.Drawing;
using System.Windows.Forms;

namespace AppProfessor
{
    partial class FormBase
    {
        // Contêiner que o Windows usa para rastrear componentes que precisam ser limpos da memória RAM
        private System.ComponentModel.IContainer components = null;

        /// Método de Limpeza: Desaloca os componentes da memória RAM quando a tela é fechada.
        /// <param name="disposing">True se os recursos gerenciados devem ser descartados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            // Se a tela estiver fechando e houver componentes pesados abertos na memória:
            if (disposing && (components != null))
            {
                components.Dispose(); // Destrói os componentes para não dar vazamento de memória (Memory Leak)
            }
            base.Dispose(disposing); // Executa o descarte padrão do próprio Windows Forms
        }

        // Região reservada para o código automático gerado pela IDE do Visual Studio.
        #region Windows Form Designer generated code

        // Método obrigatório para o suporte do Designer.
        // Configura todas as propriedades visuais, tamanhos, cores e posições dos elementos na tela.
        private void InitializeComponent()
        {
            // Criação de objetos
            Cabecalho = new System.Windows.Forms.Panel();
            btnMaximizar = new System.Windows.Forms.Label();
            Fechar = new System.Windows.Forms.Label();
            Minimizar = new System.Windows.Forms.Label();
            Titulo = new System.Windows.Forms.Label();
            
            // Pausa temporariamente o cálculo de layout dos painéis 
            //para evitar travamentos visuais enquanto os botões são adicionados
            Cabecalho.SuspendLayout();
            SuspendLayout();
            
            // CONFIGURAÇÃO DO PAINEL DE CABEÇALHO 
            // Define a cor de fundo azul escura escandinava (RGB: 12, 18, 32)
            Cabecalho.BackColor = System.Drawing.Color.FromArgb(12, 18, 32);
            
            // Coloca os botões de controle e o título para dentro do painel do cabeçalho
            Cabecalho.Controls.Add(btnMaximizar);
            Cabecalho.Controls.Add(Fechar);
            Cabecalho.Controls.Add(Minimizar);
            Cabecalho.Controls.Add(Titulo);
            
            // Dock.Top faz o painel grudar fixamente no topo da tela e esticar de ponta a ponta
            Cabecalho.Dock = System.Windows.Forms.DockStyle.Top;
            Cabecalho.Location = new System.Drawing.Point(3, 3);
            Cabecalho.Name = "Cabecalho";
            Cabecalho.Size = new System.Drawing.Size(794, 72); // Altura de 72 pixels
            Cabecalho.TabIndex = 6;

            // BOTÃO MAXIMIZAR (customizado usando Label) 
            // Anchor faz o botão ficar preso no canto superior direito 
            //e acompanha a janela se ela esticar
            btnMaximizar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnMaximizar.AutoSize = true;
            btnMaximizar.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold);
            btnMaximizar.ForeColor = System.Drawing.Color.White;
            btnMaximizar.Location = new System.Drawing.Point(709, 7);
            btnMaximizar.Name = "btnMaximizar";
            btnMaximizar.Size = new System.Drawing.Size(38, 31);
            btnMaximizar.TabIndex = 11;
            btnMaximizar.Text = "🗖"; // Caractere especial que imita o quadrado de maximizar
            btnMaximizar.Cursor = System.Windows.Forms.Cursors.Hand; // Transforma a seta do mouse em "mãozinha" de clique
            btnMaximizar.Click += new System.EventHandler(btnMaximizar_Click); // Assina o evento de clique na classe mãe

            // BOTÃO FECHAR  
            Fechar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            Fechar.AutoSize = true;
            Fechar.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            Fechar.ForeColor = System.Drawing.Color.Red; // Cor vermelha de destaque
            Fechar.Location = new System.Drawing.Point(753, 5);
            Fechar.Name = "Fechar";
            Fechar.Size = new System.Drawing.Size(35, 38);
            Fechar.TabIndex = 10;
            Fechar.Text = "X";
            Fechar.Cursor = System.Windows.Forms.Cursors.Hand;
            Fechar.Click += new System.EventHandler(Fechar_Click); // Assina o evento de fechar

            //  BOTÃO MINIMIZAR 
            Minimizar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            Minimizar.AutoSize = true;
            Minimizar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            Minimizar.ForeColor = System.Drawing.Color.White;
            Minimizar.Location = new System.Drawing.Point(671, 9);
            Minimizar.Name = "Minimizar";
            Minimizar.Size = new System.Drawing.Size(32, 28);
            Minimizar.TabIndex = 9;
            Minimizar.Text = "—";
            Minimizar.Cursor = System.Windows.Forms.Cursors.Hand;
            Minimizar.Click += new System.EventHandler(Minimizar_Click); // Assina o evento de minimizar

            //TEXTO DO TÍTULO CENTRAL 
            Titulo.AutoSize = true;
            Titulo.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold); // Fonte grande de destaque
            Titulo.ForeColor = System.Drawing.Color.White;
            Titulo.Location = new System.Drawing.Point(217, 2);
            Titulo.Name = "Titulo";
            Titulo.Size = new System.Drawing.Size(354, 67);
            Titulo.TabIndex = 8;
            Titulo.Text = "FORM BASE"; // Texto padrão que será sobrescrito pelas telas filhas
            
            // Permite arrastar a janela clicando e segurando no texto do título
            Titulo.MouseDown += new System.Windows.Forms.MouseEventHandler(Titulo_MouseDown);

            // CONFIGURAÇÕES DA JANELA PRINCIPAL (FormBase) 
            // Define o fator de escala baseado nas configurações de DPI do monitor do usuário
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            
            // Define a cor de fundo escura do corpo do formulário (RGB: 15, 23, 42)
            BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            ClientSize = new System.Drawing.Size(800, 450); // Tamanho padrão (800x450 pixels)
            
            // Adiciona o painel de cabeçalho completo para dentro dos controles do formulário
            Controls.Add(Cabecalho);
            
            // Desativa as bordas padrão do Windows. Sem isso, o design escuro moderno não funciona.
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            
            // Cria um recuo interno de 3 pixels nas bordas para servir de margem fina
            Padding = new System.Windows.Forms.Padding(3);
            Name = "FormBase";
            
            // Faz com que a tela nasça exatamente centralizada no meio do monitor do usuário
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "FormBase";
            
            // Reativa o cálculo visual de layout após todas as propriedades estarem devidamente aplicadas
            Cabecalho.ResumeLayout(false);
            Cabecalho.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // DECLARAÇÃO DOS CONTROLES:
        // 'protected' permite que as telas que herdarem (filhas) consigam enxergar e alterar esses componentes.
        protected System.Windows.Forms.Panel Cabecalho;
        protected System.Windows.Forms.Label btnMaximizar;
        protected System.Windows.Forms.Label Fechar;
        protected System.Windows.Forms.Label Minimizar;
        
        // 'public' deixa o título livre para ser alterado de qualquer lugar do código (Ex: Titulo.Text = "PAINEL ADMIN")
        public System.Windows.Forms.Label Titulo;
    }
}
