namespace AppProfessor
{
    // A palavra 'partial' significa que esta é apenas uma parte da classe Form1.
    // O Visual Studio separa o código do visual (este arquivo) do código das funções (o arquivo .cs principal).
    partial class Form1
    {
        // Container que guarda os componentes do formulário para liberá-los da memória depois
        private System.ComponentModel.IContainer components = null;

      
        /// Método Dispose: Limpa os recursos de memória que o formulário usou ao ser fechado.
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose(); // Libera os componentes visuais da memória
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code


        /// Método obrigatório para o suporte do Designer.
        /// aqui é ondeo layout da tela do professor é construído e estilizado.
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            
            // Criação dos botões, painéis e timers do sistema
            btnBloquear = new System.Windows.Forms.Button();
            btnDesbloquear = new System.Windows.Forms.Button();
            btnEnviarArquivo = new System.Windows.Forms.Button();
            painelTelas = new System.Windows.Forms.FlowLayoutPanel(); // Painel dinâmico para ver as telas dos alunos
            timerMonitoramento = new System.Windows.Forms.Timer(components); // Timer para atualizar o monitoramento
            btnSair = new System.Windows.Forms.Button();
            btnRecolherAtividades = new System.Windows.Forms.Button();
            btnTransmitir = new System.Windows.Forms.Button();
            Botoes = new System.Windows.Forms.Panel(); // Painel lateral esquerdo que agrupa os botões
            label1 = new System.Windows.Forms.Label(); // Logo do sistema ("CLS")
            
            //Pausa temporariamente o layout do painel e da janela enquanto 
            //os componentes são configurados (melhora o desempenho)
            Botoes.SuspendLayout();
            SuspendLayout();
            
            // Configuração do botão BLOQUEAR
            // Bloqueia os computadores do laboratório (impede o uso dos alunos durante a explicação)
            btnBloquear.BackColor = System.Drawing.Color.FromArgb(37, 99, 235); // Cor azul moderna
            btnBloquear.Cursor = System.Windows.Forms.Cursors.Hand; // Muda o ponteiro do mouse para a "mãozinha"
            btnBloquear.FlatAppearance.BorderSize = 0; // Remove a borda padrão 
            btnBloquear.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(29, 78, 216); // Azul escuro ao clicar
            btnBloquear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(59, 130, 246); // Azul claro ao passar o mouse
            btnBloquear.FlatStyle = System.Windows.Forms.FlatStyle.Flat; // Estilo plano moderno
            btnBloquear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnBloquear.ForeColor = System.Drawing.Color.White; // Texto em branco
            btnBloquear.Location = new System.Drawing.Point(27, 213);
            btnBloquear.Name = "btnBloquear";
            btnBloquear.Size = new System.Drawing.Size(144, 52); // Largura e Altura do botão
            btnBloquear.TabIndex = 0;
            btnBloquear.Text = "Bloquear";
            btnBloquear.UseVisualStyleBackColor = false;

            // Configuração do botão DESBLOQUEAR
            // Libera o uso dos computadores para os alunos trabalharem
            btnDesbloquear.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnDesbloquear.Cursor = System.Windows.Forms.Cursors.Hand;
            btnDesbloquear.FlatAppearance.BorderSize = 0;
            btnDesbloquear.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            btnDesbloquear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            btnDesbloquear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDesbloquear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnDesbloquear.ForeColor = System.Drawing.Color.White;
            btnDesbloquear.Location = new System.Drawing.Point(27, 283);
            btnDesbloquear.Name = "btnDesbloquear";
            btnDesbloquear.Size = new System.Drawing.Size(144, 53);
            btnDesbloquear.TabIndex = 1;
            btnDesbloquear.Text = "Desbloquear";
            btnDesbloquear.UseVisualStyleBackColor = false;

            // Configuração do botão ENVIAR ARQUIVOS
            // Permite ao professor enviar um arquivo (ex: PDFs, exercícios) para todas as máquinas da sala
            btnEnviarArquivo.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnEnviarArquivo.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEnviarArquivo.FlatAppearance.BorderSize = 0;
            btnEnviarArquivo.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            btnEnviarArquivo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            btnEnviarArquivo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEnviarArquivo.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnEnviarArquivo.ForeColor = System.Drawing.Color.White;
            btnEnviarArquivo.Location = new System.Drawing.Point(27, 379);
            btnEnviarArquivo.Name = "btnEnviarArquivo";
            btnEnviarArquivo.Size = new System.Drawing.Size(144, 35);
            btnEnviarArquivo.TabIndex = 2;
            btnEnviarArquivo.Text = "Enviar Arquivos";
            btnEnviarArquivo.UseVisualStyleBackColor = false;

            // Configuração do painelTelas (FlowLayoutPanel)
            // Central do Professor: Aqui dentro aparecerão os prints/telas de cada computador do aluno em tempo real.
            // O FlowLayoutPanel organiza as telas automaticamente lado a lado e uma embaixo da outra.
            painelTelas.AutoScroll = true; // Cria barras de rolagem se houver muitos computadores na sala
            painelTelas.BackColor = System.Drawing.Color.FromArgb(12, 18, 32); // Fundo escuro (Estilo "Modo Escuro")
            painelTelas.Dock = System.Windows.Forms.DockStyle.Fill; // Preenche todo o espaço restante da janela
            painelTelas.Location = new System.Drawing.Point(227, 75);
            painelTelas.Name = "painelTelas";
            painelTelas.Size = new System.Drawing.Size(1043, 512);
            painelTelas.TabIndex = 3;

            // Configuração do componente timerMonitoramento
            // Relógio invisível que roda em segundo plano. A cada 5 segundos (5000ms), ele dispara uma
            // ação para capturar e atualizar a imagem das telas dos alunos no painel do professor.
            timerMonitoramento.Enabled = true; // Já inicia o programa ativo e rodando
            timerMonitoramento.Interval = 5000; // Define o intervalo de atualização: 5000 milissegundos (5 segundos)

            // Configuração do botão SAIR
            // Fecha o sistema gerenciador
            btnSair.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnSair.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSair.FlatAppearance.BorderSize = 0;
            btnSair.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            btnSair.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            btnSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSair.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnSair.ForeColor = System.Drawing.Color.White;
            btnSair.Location = new System.Drawing.Point(27, 435);
            btnSair.Name = "btnSair";
            btnSair.Size = new System.Drawing.Size(144, 29);
            btnSair.TabIndex = 4;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;

            // Configuração do botão RECEBER ATIVIDADES (btnRecolherAtividades)
            // Puxa ou faz o download dos arquivos que os alunos fizeram nas máquinas de volta para o professor
            btnRecolherAtividades.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnRecolherAtividades.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRecolherAtividades.FlatAppearance.BorderSize = 0;
            btnRecolherAtividades.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            btnRecolherAtividades.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            btnRecolherAtividades.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRecolherAtividades.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnRecolherAtividades.ForeColor = System.Drawing.Color.White;
            btnRecolherAtividades.Location = new System.Drawing.Point(27, 147);
            btnRecolherAtividades.Margin = new System.Windows.Forms.Padding(2);
            btnRecolherAtividades.Name = "btnRecolherAtividades";
            btnRecolherAtividades.Size = new System.Drawing.Size(144, 49);
            btnRecolherAtividades.TabIndex = 5;
            btnRecolherAtividades.Text = "Receber Atividades";
            btnRecolherAtividades.UseVisualStyleBackColor = false;

            // Configuração do botão Transmitir a Tela
            // Transmite a tela do computador do professor para o monitor de todos os alunos do laboratório
            btnTransmitir.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnTransmitir.Cursor = System.Windows.Forms.Cursors.Hand;
            btnTransmitir.FlatAppearance.BorderSize = 0;
            btnTransmitir.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            btnTransmitir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            btnTransmitir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnTransmitir.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnTransmitir.ForeColor = System.Drawing.Color.White;
            btnTransmitir.Location = new System.Drawing.Point(27, 83);
            btnTransmitir.Name = "btnTransmitir";
            btnTransmitir.Size = new System.Drawing.Size(144, 46);
            btnTransmitir.TabIndex = 6;
            btnTransmitir.Text = "Transmitir a Tela";
            btnTransmitir.UseVisualStyleBackColor = false;
            
            // Evento Click: Vincula o botão à função que faz a transmissão funcionar (no arquivo principal)
            btnTransmitir.Click += new System.EventHandler(btnTransmitir_Click);

            // Configuração do Painel Lateral: Botoes
            // É a barra lateral esquerda cinza-escura onde ficam fixados o título e todos os botões de ação
            Botoes.BackColor = System.Drawing.Color.FromArgb(12, 18, 32);
            Botoes.Controls.Add(label1); // Adiciona o texto CLS dentro do painel
            Botoes.Controls.Add(btnSair);
            Botoes.Controls.Add(btnDesbloquear);
            Botoes.Controls.Add(btnEnviarArquivo);
            Botoes.Controls.Add(btnBloquear);
            Botoes.Controls.Add(btnRecolherAtividades);
            Botoes.Controls.Add(btnTransmitir);
            Botoes.Dock = System.Windows.Forms.DockStyle.Left; // Gruda o painel permanentemente no lado esquerdo da tela
            Botoes.Location = new System.Drawing.Point(3, 75);
            Botoes.Name = "Botoes";
            Botoes.Size = new System.Drawing.Size(224, 512); // Define a largura fixa do menu lateral (224px)
            Botoes.TabIndex = 8;

            // Configuração do texto: label1
            // Identificador visual do sistema na parte superior esquerda
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold); // Fonte grande e negrito
            label1.ForeColor = System.Drawing.Color.White;
            label1.Location = new System.Drawing.Point(41, 5);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(114, 67);
            label1.TabIndex = 7;
            label1.Text = "CLS"; // Nome do seu sistema (Computer Lab Manager / System)

            // CONFIGURAÇÃO PRINCIPAL DO FORMULÁRIO (Form1)
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font; // Ajusta o tamanho da tela conforme a resolução do monitor
            ClientSize = new System.Drawing.Size(1273, 590); // Tamanho inicial da janela (1273 x 590 pixels)
            
            // Adiciona os dois grandes blocos visuais dentro da janela principal:
            Controls.Add(painelTelas); // O grid com o monitoramento dos computadores
            Controls.Add(Botoes);      // O menu lateral esquerdo com as ferramentas
            
            Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon"))); // Ícone personalizado da aplicação
            Name = "Form1";
            WindowState = System.Windows.Forms.FormWindowState.Maximized; // Faz o software abrir em TELA CHEIA automaticamente
            
            // Finaliza e aplica a renderização visual de tudo
            Botoes.ResumeLayout(false);
            Botoes.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        // Declaração das variáveis (componentes) que foram desenhadas acima.
        // O termo 'private' garante que apenas este formulário consiga alterar diretamente esses controles.
        private System.Windows.Forms.Button btnBloquear;
        private System.Windows.Forms.Button btnDesbloquear;
        private System.Windows.Forms.Button btnEnviarArquivo;
        private System.Windows.Forms.FlowLayoutPanel painelTelas;
        private System.Windows.Forms.Timer timerMonitoramento;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Button btnRecolherAtividades;
        private System.Windows.Forms.Button btnTransmitir;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel Botoes;
    }
}
