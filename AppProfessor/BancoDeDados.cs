using System;
using System.Data.SQLite; // Essencial para o C# conseguir "conversar" com o nosso banco de dados local SQLite
using System.IO; // Usado aqui para podermos checar se o arquivo físico do banco já existe no computador

namespace AppProfessor
{
    // O coração dos dados do Control Lab System. 
    // Centraliza toda a preparação inicial e o gerenciamento das tabelas do sistema.
    public static class BancoDeDados
    {
        // Endereço de conexão. Como o SQLite é um banco de dados local, 
        // ele aponta apenas para um arquivo chamado "database_cls.db" que ficará na mesma pasta do programa.
        public static string StringConexao = "Data Source=database_cls.db;Version=3;";

        /// <summary>
        /// Roda sempre que o sistema inicia para garantir que o banco de dados e as tabelas existem.
        /// Se for a primeira vez que o programa é aberto, ele já cria tudo do zero e insere dados padrões para teste.
        /// </summary>
        public static void CriarBancoSeNaoExistir()
        {
            // Checa se é a primeira instalação (ou seja, se o arquivo do banco ainda não existe)
            if (!File.Exists("database_cls.db"))
            {
                // Pede para o SQLite gerar um arquivo de banco de dados totalmente em branco
                SQLiteConnection.CreateFile("database_cls.db");
            }

            // O bloco 'using' é uma boa prática de segurança e performance: 
            // ele abre a conexão, faz o que tem que fazer e, ao final, fecha e limpa a memória sozinho.
            using (SQLiteConnection conexao = new SQLiteConnection(StringConexao))
            {
                // Inicia efetivamente a comunicação com o banco
                conexao.Open();

                // --- TABELA DE PROFESSORES ---
                // Onde guardamos os logins de quem vai gerenciar o laboratório
                string sqlProfessores = @"
                    CREATE TABLE IF NOT EXISTS Professores (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT, -- Identificador único numérico que cresce sozinho (1, 2, 3...)
                        Nome TEXT NOT NULL,                  -- Nome de exibição do docente
                        Usuario TEXT UNIQUE NOT NULL,        -- Login para entrar no sistema (UNIQUE garante que não existirão dois iguais)
                        Senha TEXT NOT NULL,                 -- Senha de acesso
                        Materia TEXT NOT NULL,               -- Disciplina que o professor leciona
                        Email TEXT UNIQUE NOT NULL,          -- E-mail para contato
                        Privilegio TEXT NOT NULL             -- Define o que a pessoa pode fazer (Ex: 'Admin' configura a rede, 'Professor' só dá aula)
                    )";

                // Pega o texto SQL que montamos acima e manda o banco executar.
                using (SQLiteCommand cmd = new SQLiteCommand(sqlProfessores, conexao))
                {
                    // O 'ExecuteNonQuery' é o comando certo para quando queremos alterar a estrutura do banco (CREATE) 
                    // ou inserir/atualizar dados (INSERT, UPDATE), pois não esperamos que o banco nos devolva uma tabela como resposta.
                    cmd.ExecuteNonQuery();
                }

                // --- TABELA DE LABORATÓRIOS ---
                // Serve para organizar as máquinas físicas em suas respectivas salas
                string sqlLabs = @"
                    CREATE TABLE IF NOT EXISTS Laboratorios (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nome TEXT UNIQUE NOT NULL -- Identificação da sala (Ex: 'LAB de Redes', 'LAB 1')
                    )";
                using (SQLiteCommand cmd = new SQLiteCommand(sqlLabs, conexao)) { cmd.ExecuteNonQuery(); }

                // --- TABELA DE MÁQUINAS (ALUNOS) ---
                // Fundamental para o funcionamento da rede: mapeia quem é cada PC e em qual sala ele está alocado
                string sqlMaquinas = @"
                    CREATE TABLE IF NOT EXISTS Maquinas (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Hostname TEXT NOT NULL,        -- Nome que aparece no Windows (Ex: 'DESKTOP-ALUNO-05')
                        EndMac TEXT UNIQUE NOT NULL,   -- Endereço físico da placa de rede (é o verdadeiro RG da máquina, nunca muda)
                        LabId INTEGER NOT NULL,        -- Informa a qual laboratório este PC pertence
                        
                        -- A Foreign Key (Chave Estrangeira) é uma trava de integridade do banco:
                        -- Ela impede que a gente cadastre um computador em uma sala que não existe.
                        FOREIGN KEY(LabId) REFERENCES Laboratorios(Id)
                    )";
                using (SQLiteCommand cmd = new SQLiteCommand(sqlMaquinas, conexao)) { cmd.ExecuteNonQuery(); }


                // POPULANDO DADOS PADRÕES (Apenas na primeira vez que o sistema roda)

                // --- CRIAÇÃO DO ADMINISTRADOR GERAL ---
                // O COUNT(1) conta quantos usuários 'admin' existem. É mais rápido que fazer um SELECT *
                string verificaAdmin = "SELECT COUNT(1) FROM Professores WHERE Usuario = 'admin'";
                using (SQLiteCommand cmdVerifica = new SQLiteCommand(verificaAdmin, conexao))
                {
                    // Se o resultado for 0, o banco é virgem. Precisamos criar um admin para o TI conseguir logar na primeira vez!
                    if (Convert.ToInt32(cmdVerifica.ExecuteScalar()) == 0)
                    {
                        string sqlAdmin = "INSERT INTO Professores (Nome, Usuario, Senha, Materia, Email, Privilegio) VALUES ('Administrador do Sistema', 'admin', 'Admin@123!', 'TI', 'admin@cls.com', 'Admin')";
                        using (SQLiteCommand cmdAdmin = new SQLiteCommand(sqlAdmin, conexao)) { cmdAdmin.ExecuteNonQuery(); }
                    }
                }

                // --- CRIAÇÃO DO PROFESSOR GENÉRICO ---
                string verificaProfessor = "SELECT COUNT(1) FROM Professores WHERE Usuario = 'professor'";
                using (SQLiteCommand cmdVerificaProf = new SQLiteCommand(verificaProfessor, conexao))
                {
                    if (Convert.ToInt32(cmdVerificaProf.ExecuteScalar()) == 0)
                    {
                        // Cria uma conta básica para uso rápido. Note que o privilégio 'Professor' 
                        // vai bloquear o acesso dele às telas sensíveis de configuração da rede.
                        string sqlProf = "INSERT INTO Professores (Nome, Usuario, Senha, Materia, Email, Privilegio) VALUES ('Professor', 'professor', 'Prof@123!', 'Geral', 'substituto@cls.com', 'Professor')";
                        using (SQLiteCommand cmdProf = new SQLiteCommand(sqlProf, conexao)) { cmdProf.ExecuteNonQuery(); }
                    }
                }

                // --- CRIAÇÃO DO LABORATÓRIO PADRÃO ---
                string verificaLab = "SELECT COUNT(1) FROM Laboratorios";
                using (SQLiteCommand cmdVerificaLab = new SQLiteCommand(verificaLab, conexao))
                {
                    if (Convert.ToInt32(cmdVerificaLab.ExecuteScalar()) == 0)
                    {
                        // Cadastra um primeiro laboratório genérico para evitar que 
                        // as primeiras máquinas conectadas fiquem "órfãs" de sala.
                        string insereLab = "INSERT INTO Laboratorios (Nome) VALUES ('LAB1')";
                        using (SQLiteCommand cmdLab = new SQLiteCommand(insereLab, conexao)) { cmdLab.ExecuteNonQuery(); }
                    }
                }
            }
        }
    }
}