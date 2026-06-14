namespace AppProfessor
{
    // Classe parcial que se une à lógica do painel do Administrador
    partial class FormAdmin
    {
        /// Variável de controle do designer para gerenciar os componentes da memória RAM.
        private System.ComponentModel.IContainer components = null;

        /// Método responsável por limpar os recursos e componentes de tela da memória quando a janela é fechada.
        /// <param name="disposing">true se os recursos gerenciados devem ser descartados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose(); // Esvazia o container de componentes
            }
            base.Dispose(disposing); // Executa a limpeza padrão da classe pai (Form)
        }

        #region Código gerado pelo Windows Form Designer

        /// Método obrigatório do Windows Forms. Ele é executado na inicialização 
        /// e constrói tudo o que você vê visualmente na tela de administração.
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAdmin));
            
            //INSTANCIAÇÃO DOS ELEMENTOS VISUAIS 
            dgvUsuarios = new DataGridView();          // Tabela para listar os professores/usuários cadastrados
            btnExcluir = new Button();                // Botão para deletar usuários
            btnSair = new Button();                   // Botão para fechar ou deslogar
            btnNovo = new Button();                   // Botão para criar um novo registro
            btnEditar = new Button();                 // Botão para modificar um registro existente
            grpEdicao = new GroupBox();               // Painel de grupo que esconde/mostra os campos de formulário
            cmbNivel = new ComboBox();                // Caixa de seleção para o nível de acesso (Ex: Admin, Professor)
            btnCancelar = new Button();               // Botão para desistir da edição atual
            btnSalvarEdicao = new Button();           // Botão para confirmar o cadastro/edição no banco
            label5 = new Label();                     // Texto descritivo para o campo E-mail
            label4 = new Label();                     // Texto descritivo para o campo Matéria
            label3 = new Label();                     // Texto descritivo para o campo Senha
            label2 = new Label();                     // Texto descritivo para o campo Usuário
            txtEmail = new TextBox();                 // Campo de digitação do e-mail
            txtMateria = new TextBox();               // Campo de digitação da matéria do professor
            txtSenha = new TextBox();                 // Campo de digitação da senha
            txtUsuario = new TextBox();               // Campo de digitação do nome de login
            btnGerenciarMaquinas = new Button();      // Botão para abrir o painel de computadores e salas
            
            // Pausa temporariamente o desenho dos layouts para não bugar a tela enquanto configura os tamanhos
            Cabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            grpEdicao.SuspendLayout();
            SuspendLayout();
            
            // CONFIGURAÇÃO DOS COMPONENTES HERDADOS (FormBase)
            
            // Painel Superior de Cabeçalho
            Cabecalho.Size = new Size(1084, 72);
            
            // Botão Maximizar (Herdado)
            btnMaximizar.Location = new Point(1005, 2);
            
            // Botão Fechar X (Herdado)
            Fechar.Location = new Point(1049, 2);
            
            // Botão Minimizar (Herdado)
            Minimizar.Location = new Point(967, 4);
            
            // Texto do Título Principal (Herdado)
            Titulo.Location = new Point(387, 2);

            // CONFIGURAÇÃO DOS COMPONENTES DA TELA ADMIN
            
            // TABELA DE USUÁRIOS (DataGridView)
            dgvUsuarios.AllowUserToAddRows = false;    // Impede o usuário de criar linhas direto clicando na tabela
            dgvUsuarios.AllowUserToDeleteRows = false; // Impede o usuário de deletar linhas usando a tecla 'Delete'
            dgvUsuarios.AllowUserToOrderColumns = true; // Permite reordenar as colunas arrastando com o mouse
            // Faz com que a tabela estique e acompanhe o tamanho da janela se o Admin maximizar a tela:
            dgvUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // As colunas se autoajustam para preencher a tela inteira
            dgvUsuarios.BackgroundColor = Color.FromArgb(12, 18, 32); // Cor de fundo escura personalizada do sistema CLS
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Location = new Point(3, 81);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;               // Bloqueia a edição direta nas células da tabela
            dgvUsuarios.RowHeadersWidth = 51;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Ao clicar em uma célula, seleciona a linha inteira do usuário
            dgvUsuarios.Size = new Size(1084, 304);
            dgvUsuarios.TabIndex = 0;

            //BOTÃO EXCLUIR
            btnExcluir.Anchor = AnchorStyles.Bottom;    // Mantém o botão fixo na parte inferior da tela
            btnExcluir.BackColor = Color.FromArgb(37, 99, 235); // Azul padrão CLS
            btnExcluir.Cursor = Cursors.Hand;           // Muda o ponteiro do mouse para a "mãozinha" de clique
            btnExcluir.FlatAppearance.BorderSize = 0;
            btnExcluir.FlatStyle = FlatStyle.Flat;     // Remove as bordas feias padrão do Windows antigo
            btnExcluir.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExcluir.ForeColor = Color.White;
            btnExcluir.Location = new Point(549, 410);
            btnExcluir.Size = new Size(104, 31);
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;

            //BOTÃO SAIR
            btnSair.Anchor = AnchorStyles.Bottom;
            btnSair.BackColor = Color.FromArgb(37, 99, 235);
            btnSair.Cursor = Cursors.Hand;
            btnSair.FlatAppearance.BorderSize = 0;
            btnSair.FlatStyle = FlatStyle.Flat;
            btnSair.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSair.ForeColor = Color.White;
            btnSair.Location = new Point(659, 411);
            btnSair.Size = new Size(103, 30);
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;

            //BOTÃO ADICIONAR (NOVO)
            btnNovo.Anchor = AnchorStyles.Bottom;
            btnNovo.BackColor = Color.FromArgb(37, 99, 235);
            btnNovo.Cursor = Cursors.Hand;
            btnNovo.FlatAppearance.BorderSize = 0;
            btnNovo.FlatStyle = FlatStyle.Flat;
            btnNovo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNovo.ForeColor = Color.White;
            btnNovo.Location = new Point(334, 410);
            btnNovo.Size = new Size(100, 31);
            btnNovo.Text = "Adicionar";
            btnNovo.UseVisualStyleBackColor = false;

            // --- BOTÃO EDITARES ---
            btnEditar.Anchor = AnchorStyles.Bottom;
            btnEditar.BackColor = Color.FromArgb(37, 99, 235);
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(440, 410);
            btnEditar.Size = new Size(103, 31);
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;

            //GRUPO CAIXA DE EDIÇÃO (Formulário Inferior)
            grpEdicao.Anchor = AnchorStyles.Bottom;
            // Adiciona todos os campos de texto e labels de cadastro dentro deste painel agrupador
            grpEdicao.Controls.Add(cmbNivel);
            grpEdicao.Controls.Add(btnCancelar);
            grpEdicao.Controls.Add(btnSalvarEdicao);
            grpEdicao.Controls.Add(label5);
            grpEdicao.Controls.Add(label4);
            grpEdicao.Controls.Add(label3);
            grpEdicao.Controls.Add(label2);
            grpEdicao.Controls.Add(txtEmail);
            grpEdicao.Controls.Add(txtMateria);
            grpEdicao.Controls.Add(txtSenha);
            grpEdicao.Controls.Add(txtUsuario);
            grpEdicao.Location = new Point(180, 496);
            grpEdicao.Size = new Size(763, 118);
            grpEdicao.TabStop = false;

            //COMBO BOX (NÍVEL DE ACESSO)
            cmbNivel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cmbNivel.FormattingEnabled = true;
            cmbNivel.Location = new Point(274, 84);
            cmbNivel.Size = new Size(151, 28);

            //BOTÃO CANCELAR EDIÇÃO
            btnCancelar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCancelar.BackColor = Color.FromArgb(37, 99, 235);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(607, 58);
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;

            //BOTÃO SALVAR EDIÇÃO
            btnSalvarEdicao.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSalvarEdicao.BackColor = Color.FromArgb(37, 99, 235);
            btnSalvarEdicao.FlatAppearance.BorderSize = 0;
            btnSalvarEdicao.FlatStyle = FlatStyle.Flat;
            btnSalvarEdicao.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSalvarEdicao.ForeColor = Color.White;
            btnSalvarEdicao.Location = new Point(607, 23);
            btnSalvarEdicao.Size = new Size(94, 29);
            btnSalvarEdicao.Text = "Salvar";
            btnSalvarEdicao.UseVisualStyleBackColor = false;

            //LABELS DESCRITIVOS (Rótulos dos campos)
            label5.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(490, 27);
            label5.Text = "E-mail";

            label4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(365, 27);
            label4.Text = "Matéria";

            label3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(234, 27);
            label3.Text = "Senha";

            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(81, 28);
            label2.Text = "Usuário";

            //CAMPOS DE TEXTO (TextBoxes)
            txtEmail.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtEmail.Location = new Point(456, 50);
            txtEmail.Size = new Size(125, 27);

            txtMateria.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtMateria.Location = new Point(325, 50);
            txtMateria.Size = new Size(125, 27);

            txtSenha.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtSenha.Location = new Point(194, 50);
            txtSenha.Name = "txtSenha";
            txtSenha.PasswordChar = '*'; // Mascara a digitação exibindo asteriscos no lugar da senha
            txtSenha.Size = new Size(125, 27);
            txtSenha.UseSystemPasswordChar = true; // Força a máscara segura nativa do Windows

            txtUsuario.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtUsuario.Location = new Point(59, 50);
            txtUsuario.Size = new Size(125, 27);

            //BOTÃO GERENCIAR MÁQUINAS (Abre outra janela)
            btnGerenciarMaquinas.Anchor = AnchorStyles.Bottom;
            btnGerenciarMaquinas.BackColor = Color.FromArgb(37, 99, 235);
            btnGerenciarMaquinas.Cursor = Cursors.Hand;
            btnGerenciarMaquinas.FlatAppearance.BorderSize = 0;
            btnGerenciarMaquinas.FlatStyle = FlatStyle.Flat;
            btnGerenciarMaquinas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGerenciarMaquinas.ForeColor = Color.White;
            btnGerenciarMaquinas.Location = new Point(456, 456);
            btnGerenciarMaquinas.Size = new Size(190, 43);
            btnGerenciarMaquinas.Text = "Gerenciar Máquinas";
            btnGerenciarMaquinas.UseVisualStyleBackColor = false;
            // Vincula o evento do clique a uma função de execução direta
            btnGerenciarMaquinas.Click += btnGerenciarMaquinas_Click;

            //PROPRIEDADES DA JANELA PRINCIPAL (FormAdmin)
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42); 
            ClientSize = new Size(1090, 665); // Tamanho padrão da janela
            
            // Adiciona todos os botões e painéis criados à lista de controles do formulário
            Controls.Add(btnGerenciarMaquinas);
            Controls.Add(btnEditar);
            Controls.Add(btnNovo);
            Controls.Add(btnSair);
            Controls.Add(btnExcluir);
            Controls.Add(dgvUsuarios);
            Controls.Add(grpEdicao);
            
            FormBorderStyle = FormBorderStyle.Fixed3D; // Janela em estilo moderno 3D fixo
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormAdmin";
            Text = "FormAdmin";
            TransparencyKey = Color.DarkGray;

            // Gerencia a ordem de sobreposição dos elementos na tela (Z-Index)
            Controls.SetChildIndex(grpEdicao, 0);
            Controls.SetChildIndex(dgvUsuarios, 0);
            Controls.SetChildIndex(btnExcluir, 0);
            Controls.SetChildIndex(btnSair, 0);
            Controls.SetChildIndex(btnNovo, 0);
            Controls.SetChildIndex(btnEditar, 0);
            Controls.SetChildIndex(btnGerenciarMaquinas, 0);
            Controls.SetChildIndex(Cabecalho, 0); // Garante que o cabeçalho fique no topo visual correto
            
            // Retoma a renderização de layout normal agora com tudo configurado
            Cabecalho.ResumeLayout(false);
            Cabecalho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            grpEdicao.ResumeLayout(false);
            grpEdicao.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        //DECLARAÇÃO DE VARIÁVEIS DOS COMPONENTES DA INTERFACE
        private DataGridView dgvUsuarios;
        private Button btnExcluir;
        private Button btnSair;
        private Button btnNovo;
        private Button btnEditar;
        private GroupBox grpEdicao;
        private TextBox txtEmail;
        private TextBox txtMateria;
        private TextBox txtSenha;
        private TextBox txtUsuario;
        private Label label3;
        private Label label2;
        private Label label5;
        private Label label4;
        private Button btnCancelar;
        private Button btnSalvarEdicao;
        private ComboBox cmbNivel;
        private Button btnGerenciarMaquinas;
    }
}
