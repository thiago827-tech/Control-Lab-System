using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace AppProfessor
{
    // Esta classe gerencia as ações e cliques da tela.
    // é classe partial porque se une ao arquivo Designer.cs e herda de FormBase.
    public partial class FormAdmin : FormBase
    {
        // VARIÁVEIS DE CONTROLE DE ESTADO (Flags da Janela)
        private int usuarioSelecionadoId = 0; // Armazena o ID do banco de dados do professor clicado na tabela
        private bool modoInclusao = false;     // Flag: true = modo "Adicionar Novo"; false = modo "Editar Existente"

        /// Construtor da Classe: É executado assim que a tela começa a ser criada na memória.
        public FormAdmin()
        {
            // Método automático do Designer que desenha fisicamente os botões e tabelas na tela
            InitializeComponent();

            // CONFIGURAÇÃO VISUAL DO FORMBASE (Herança de Design) 
            
            // Garante que o painel de cabeçalho fique atrás dos outros controles, evitando bugs de sobreposição
            if (Cabecalho != null) Cabecalho.SendToBack();
            
            // Altera o texto do título herdado lá do topo da tela para identificar esta janela
            if (Titulo != null) this.Titulo.Text = "PAINEL DE ADMINISTRAÇÃO";

            // Remove a borda padrão e antiga do Windows (Barra azul clássica) para aplicar o visual minimalista moderno
            this.FormBorderStyle = FormBorderStyle.None;
            
            // EVENTO DE CARREGAMENTO INICIAL DA TELA (Load)
            this.Load += (s, e) =>
            {
                // Busca as informações no banco de dados SQLite e preenche a tabela assim que a tela abre
                CarregarUsuarios();
                
                // Se o ComboBox (Menu de seleção) de Nível de acesso estiver vazio, preenche com as regras do sistema
                if (cmbNivel.Items.Count == 0)
                {
                    cmbNivel.Items.Add("Professor");
                    cmbNivel.Items.Add("Admin");
                }

                // Esconde o painel inferior de edição/cadastro. 
                // Ele só vai aparecer se o Admin clicar em "Adicionar" ou "Editar"
                grpEdicao.Visible = false; 
            };

            //VINCULAÇÃO DE EVENTOS DE CLIQUE DOS BOTÕES PRINCIPAIS
            btnExcluir.Click += (s, e) => ExcluirUsuario();      // Aciona o método para deletar do banco
            btnSair.Click += (s, e) => this.Close();             // Fecha a janela atual e volta para a anterior
            btnNovo.Click += (s, e) => IniciarNovoUsuario();     // Limpa os campos e abre o modo de inclusão
            btnEditar.Click += (s, e) => IniciarEdicaoUsuario(); // Puxa os dados da tabela e abre o modo de edição

            // Botões de comando internos que ficam escondidos dentro da área de cadastro (grpEdicao)
            btnSalvarEdicao.Click += (s, e) => SalvarDados();     // Decide se faz INSERT ou UPDATE no banco
            btnCancelar.Click += (s, e) => CancelarEdicao();     // Desiste da operação e limpa a interface

            //MÁSCARA VISUAL DE SENHA NA TABELA (DataGridView) 
            dgvUsuarios.CellFormatting += (s, e) =>
            {
                // Intercepta o momento em que o Windows está desenhando as células na tela.
                // Se a coluna atual se chamar "Senha" e contiver texto, substitui visualmente por estrelinhas.
                if (dgvUsuarios.Columns[e.ColumnIndex].Name == "Senha" && e.Value != null)
                {
                    e.Value = "********"; // Altera apenas o desenho na tela, o dado real na memória continua intacto
                }
            };
        }

        // CONEXÃO COM O BANCO: Busca todos os usuários da tabela 'Professores' e joga na grade de visualização.
        private void CarregarUsuarios()
        {
            // Abre uma conexão segura com o SQLite usando a String de Conexao centralizada na classe 'BancoDeDados'
            using (SQLiteConnection conexao = new SQLiteConnection(BancoDeDados.StringConexao))
            {
                conexao.Open(); // Abre as portas do arquivo de banco de dados
                
                // Instrução SQL para trazer as colunas necessárias da tabela
                string sql = "SELECT Id, Nome, Usuario, Senha, Materia, Email, Privilegio FROM Professores";
                
                // O DataAdapter serve como uma "ponte" para sugar os dados do SQL e traduzir para o C#
                using (SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conexao))
                {
                    DataTable dt = new DataTable(); // Cria uma tabela de dados vazia na memória RAM
                    da.Fill(dt);                    // Preenche essa tabela com os resultados trazidos pelo banco
                    dgvUsuarios.DataSource = dt;    // Joga a tabela preenchida direto dentro do componente visual da tela
                }
            } // O 'using' fecha a conexão com o banco automaticamente aqui, mesmo se ocorrer um erro interno
        }

        // Prepara a interface para cadastrar um Professor do zero (INSERT)
        private void IniciarNovoUsuario()
        {
            modoInclusao = true;     // Ativa a flag informando que a operação atual é uma NOVO CADASTRO
            usuarioSelecionadoId = 0; // Zera o ID, pois o novo usuário ainda não existe no banco de dados

            // Limpa qualquer resquício de texto que tenha ficado digitado nas caixas
            txtUsuario.Clear();
            txtSenha.Clear();
            txtMateria.Clear();
            txtEmail.Clear();
            cmbNivel.SelectedIndex = 0; // Reseta o menu de nível para a primeira opção ("Professor")

            // REGRA DE INTERFACE: Bloqueia os botões de controle de fundo e a tabela.
            // Isso impede que o administrador clique em outra linha ou tente deletar algo enquanto cadastra.
            dgvUsuarios.Enabled = false;
            btnNovo.Enabled = false;
            btnEditar.Enabled = false;
            btnExcluir.Enabled = false;

            grpEdicao.Visible = true; // Torna o painel de digitação visível na tela
        }

        //Captura o registro selecionado na tabela e carrega nos campos para modificação (UPDATE)
        private void IniciarEdicaoUsuario()
        {
            // Verifica se o Administrador realmente clicou em alguma linha da tabela antes de apertar Editar
            if (dgvUsuarios.SelectedRows.Count > 0)
            {
                modoInclusao = false; // Desativa a flag de inclusão (O sistema agora sabe que é uma EDIÇÃO)
                
                // Captura o ID oculto da linha que está selecionada na tabela (primeira linha do índice [0])
                usuarioSelecionadoId = Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["Id"].Value);

                // Puxa os dados textuais diretamente das células da tabela e joga para dentro das caixas de texto
                txtUsuario.Text = dgvUsuarios.SelectedRows[0].Cells["Usuario"].Value.ToString();
                txtSenha.Text = dgvUsuarios.SelectedRows[0].Cells["Senha"].Value.ToString();
                txtMateria.Text = dgvUsuarios.SelectedRows[0].Cells["Materia"].Value.ToString();
                txtEmail.Text = dgvUsuarios.SelectedRows[0].Cells["Email"].Value.ToString();
                cmbNivel.SelectedItem = dgvUsuarios.SelectedRows[0].Cells["Privilegio"].Value.ToString();

                // REGRA DE INTERFACE: Trava os controles de fundo para manter o foco total na alteração dos dados
                dgvUsuarios.Enabled = false;
                btnNovo.Enabled = false;
                btnEditar.Enabled = false;
                btnExcluir.Enabled = false;

                grpEdicao.Visible = true; // Mostra o painel inferior preenchido com os dados antigos para alteração
            }
            else
            {
                // Se ele clicou no botão com a tabela vazia ou sem selecionar ninguém, avisa com uma mensagem
                MessageBox.Show("Selecione um usuário na tabela clicando na linha inteira para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Cancela qualquer operação pendente, oculta o formulário e destrava a tela principal
        private void CancelarEdicao()
        {
            grpEdicao.Visible = false;    // Esconde o painel inferior de digitação
            dgvUsuarios.Enabled = true;   // Libera a tabela para cliques novamente
            btnNovo.Enabled = true;       // Reativa o botão Novo
            btnEditar.Enabled = true;     // Reativa o botão Editar
            btnExcluir.Enabled = true;    // Reativa o botão Excluir
            dgvUsuarios.ClearSelection(); // Limpa as seleções da tabela para não deixar nenhuma linha marcada
        }

        //Valida os dados e decide se vai disparar um comando INSERT ou UPDATE
        private void SalvarDados()
        {
            // Verifica se os campos cruciais estão em branco ou cheios de espaços
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtSenha.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Preencha Usuário, Senha e E-mail!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Aborta a execução da função imediatamente se houver campos em branco
            }

            //VALIDAÇÃO 2: CRITÉRIOS DE SEGURANÇA DA SENHA (REGRAS CLS)
            string senha = txtSenha.Text;
            bool temMaiuscula = false;
            bool temEspecial = false;

            // Varre a string da senha caractere por caractere para checar a complexidade
            foreach (char caractere in senha)
            {
                if (char.IsUpper(caractere)) temMaiuscula = true;       // Achou pelo menos uma letra maiúscula
                if (!char.IsLetterOrDigit(caractere)) temEspecial = true; // Achou um caractere especial (Ex: @, #, !)
            }

            // Se a senha falhar em qualquer um dos critérios de barreira:
            if (senha.Length < 8 || !temMaiuscula || !temEspecial)
            {
                MessageBox.Show("Por segurança, a senha deve ter no mínimo 8 caracteres, contendo pelo menos 1 letra maiúscula e 1 caractere especial (ex: @, #, !).", "Senha Fraca", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSenha.Clear(); // Apaga a senha fraca digitada
                txtSenha.Focus(); // Coloca o cursor do teclado de volta no campo de senha
                return;           // Aborta a gravação no banco de dados
            }

            // Abre a conexão com o banco para iniciar o salvamento
            using (SQLiteConnection conexao = new SQLiteConnection(BancoDeDados.StringConexao))
            {
                conexao.Open();

                // RAMIFICAÇÃO: INSERÇÃO DE NOVO REGISTRO (INSERT)
                if (modoInclusao == true)
                {
                    // Validação de Duplicidade: Verifica se já existe o mesmo Usuário ou E-mail cadastrado
                    string sqlVerifica = "SELECT COUNT(1) FROM Professores WHERE Usuario = @usuario OR Email = @email";
                    using (SQLiteCommand cmdVerifica = new SQLiteCommand(sqlVerifica, conexao))
                    {
                        // Passa os parâmetros sempre em letras minúsculas (.ToLower()) para evitar burlar com "Admin" e "admin"
                        cmdVerifica.Parameters.AddWithValue("@usuario", txtUsuario.Text.ToLower());
                        cmdVerifica.Parameters.AddWithValue("@email", txtEmail.Text.ToLower());
                        
                        // ExecuteScalar executa a contagem. Se o retorno for maior que 0, o usuário já existe
                        if (Convert.ToInt32(cmdVerifica.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Já existe um cadastro com este Usuário ou E-mail!", "Conflito", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return; // Aborta para não duplicar dados no banco
                        }
                    }

                    // Pega a primeira letra da caixa de usuário, joga para Maiúscula e junta com o resto do texto em minúsculo.
                    string nomeFormatado = char.ToUpper(txtUsuario.Text[0]) + txtUsuario.Text.Substring(1).ToLower();

                    // Comando SQL estruturado para inserção segura
                    string sqlInsert = "INSERT INTO Professores (Nome, Usuario, Senha, Materia, Email, Privilegio) VALUES (@nome, @usuario, @senha, @materia, @email, @privilegio)";
                    using (SQLiteCommand cmd = new SQLiteCommand(sqlInsert, conexao))
                    {
                        PreencherParametrosComuns(cmd); // Chama a função auxiliar para carregar as caixas de texto no SQL
                        cmd.Parameters.AddWithValue("@nome", nomeFormatado); // Adiciona o nome formatado bonitinho
                        
                        cmd.ExecuteNonQuery(); // Executa a gravação física no arquivo SQLite
                        MessageBox.Show("Usuário criado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                //RAMIFICAÇÃO: ATUALIZAÇÃO DE REGISTRO EXISTENTE (UPDATE)
                else
                {
                    // Puxa o nome original que estava na tabela antes da edição
                    string usuarioAtual = dgvUsuarios.SelectedRows[0].Cells["Usuario"].Value.ToString();
                    
                    // Se o usuário selecionado for o "admin chefe" e o Admin tentar mudar esse login para outra coisa, o sistema barra.
                    if (usuarioAtual == "admin" && txtUsuario.Text.ToLower() != "admin")
                    {
                        MessageBox.Show("Você não pode mudar o 'Nome de Usuário' do Admin chefe!", "Bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return; // Aborta o update
                    }

                    // Comando SQL estruturado focado no ID específico que está sendo editado
                    string sqlUpdate = "UPDATE Professores SET Usuario = @usuario, Senha = @senha, Materia = @materia, Email = @email, Privilegio = @privilegio WHERE Id = @id";
                    using (SQLiteCommand cmd = new SQLiteCommand(sqlUpdate, conexao))
                    {
                        PreencherParametrosComuns(cmd); // Mapeia os parâmetros comuns
                        cmd.Parameters.AddWithValue("@id", usuarioSelecionadoId); // Informa qual ID vai sofrer a alteração
                        
                        cmd.ExecuteNonQuery(); // Executa a atualização no banco
                        MessageBox.Show("Dados atualizados com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }

            CarregarUsuarios(); // Recarrega a tabela para mostrar as alterações atualizadas imediatamente
            CancelarEdicao();   // Fecha o painel de edição e limpa a tela para o estado normal
        }

        //Evita repetição de código mapeando os dados dos inputs visuais para os parâmetros seguros do SQLite
        private void PreencherParametrosComuns(SQLiteCommand cmd)
        {
            cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text.ToLower()); // Salva sempre o login em minúsculo
            cmd.Parameters.AddWithValue("@senha", txtSenha.Text);
            cmd.Parameters.AddWithValue("@materia", txtMateria.Text);
            cmd.Parameters.AddWithValue("@email", txtEmail.Text.ToLower());     // Salva sempre o e-mail em minúsculo
            cmd.Parameters.AddWithValue("@privilegio", cmbNivel.SelectedItem.ToString()); // Captura o texto do Dropdown (Admin/Professor)
        }

        //Deleta permanentemente o professor selecionado da tabela
        private void ExcluirUsuario()
        {
            // Garante que o usuário clicou em uma linha válida da tabela antes de prosseguir
            if (dgvUsuarios.SelectedRows.Count > 0)
            {
                // Captura o ID e o login do professor da linha marcada
                int id = Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["Id"].Value);
                string usuario = dgvUsuarios.SelectedRows[0].Cells["Usuario"].Value.ToString();

                // Se o login capturado for "admin", impede a deleção. 
                // Sem isso, o admin poderia apagar a própria conta master por acidente e quebrar o sistema do laboratório.
                if (usuario == "admin")
                {
                    MessageBox.Show("Você não pode excluir o Administrador principal!", "Segurança", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Aborta o método de exclusão
                }

                // Caixa de confirmação dupla com botões de Sim e Não para evitar cliques acidentais
                var confirmacao = MessageBox.Show($"Deseja excluir permanentemente o acesso de '{usuario}'?", "Excluir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmacao == DialogResult.Yes) // Se o usuário confirmou e clicou em SIM:
                {
                    using (SQLiteConnection conexao = new SQLiteConnection(BancoDeDados.StringConexao))
                    {
                        conexao.Open();
                        string sql = "DELETE FROM Professores WHERE Id = @id";
                        using (SQLiteCommand cmd = new SQLiteCommand(sql, conexao))
                        {
                            cmd.Parameters.AddWithValue("@id", id); // Vincula o ID alvo da exclusão
                            cmd.ExecuteNonQuery();                 // Executa o comando DELETE no banco
                            
                            MessageBox.Show("Usuário removido!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CarregarUsuarios(); // Atualiza a tabela para fazer o usuário sumir da tela na mesma hora
                        }
                    }
                }
            }
        }

        //Abre a janela de gerenciamento de computadores sem quebras visuais
        private void btnGerenciarMaquinas_Click(object sender, EventArgs e)
        {
            FormMaquinas telaMaquinas = new FormMaquinas(); // Instancia a nova janela de máquinas na memória

            telaMaquinas.StartPosition = FormStartPosition.Manual; // Desliga a criação em posições automáticas do Windows
            telaMaquinas.Location = this.Location; // Copia as coordenadas exatas X e Y de onde a tela Admin está posicionada na área de trabalho

            this.Hide(); // Oculta a janela de Administração (Dá o efeito de que sumiu instantaneamente)
            telaMaquinas.ShowDialog(); // Abre a tela de Máquinas de forma travada (Modal). O código fica pausado aqui enquanto ela estiver aberta.

            // ASSIM QUE A TELA DE MÁQUINAS FOR FECHADA:
            this.Show(); // O painel Admin ressurge exatamente no mesmo lugar onde o usuário o deixou!
        }
    }
}
