using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;
using System.Drawing; // Necessário para a trava de tamanho (Size)

namespace AppProfessor
{
    public partial class FormLaboratorios : FormBase
    {
        private int idSelecionado = 0;

        public FormLaboratorios()
        {
            InitializeComponent();

            // CONFIGURAÇÃO VISUAL 
            if (Cabecalho != null) Cabecalho.SendToBack();
            if (Titulo != null) this.Titulo.Text = "LABORATORIOS";

            //Esconde o botão maximizar, remove bordas e centraliza
            if (btnMaximizar != null) btnMaximizar.Visible = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            btnSalvar.Click += (s, e) => SalvarLab();
            btnEditar.Click += (s, e) => PrepararEdicao();
            btnExcluir.Click += (s, e) => ExcluirLab();
            btnVoltar.Click += (s, e) => this.Close();
        }

        // CONGELA O TAMANHO 
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Carrega os dados
            CarregarLabs();

            // Diz ao Windows que a janela não pode crescer nem diminuir
            this.MaximumSize = this.Size;
            this.MinimumSize = this.Size;
        }

        // TRAVA 3: BLOQUEIA AS BORDAS PARA O MOUSE 
        protected override void WndProc(ref Message m)
        {
            const int WM_NCHITTEST = 0x84;
            const int HTCLIENT = 0x1;

            if (m.Msg == WM_NCHITTEST)
            {
                base.WndProc(ref m);
                // Bloqueia as setas de redimensionamento do Windows
                if (m.Result.ToInt32() >= 10 && m.Result.ToInt32() <= 17)
                {
                    m.Result = (IntPtr)HTCLIENT;
                }
                return;
            }
            base.WndProc(ref m);
        }

        // MÉTODOS DO BANCO DE DADOS (Intactos) 
        private void CarregarLabs()
        {
            using (SQLiteConnection conexao = new SQLiteConnection(BancoDeDados.StringConexao))
            {
                conexao.Open();
                string sql = "SELECT Id, Nome FROM Laboratorios";
                using (SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conexao))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvLabs.DataSource = dt;
                }
            }
        }

        private void SalvarLab()
        {
            if (string.IsNullOrWhiteSpace(txtNomeLab.Text))
            {
                MessageBox.Show("Digite o nome do Laboratório!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SQLiteConnection conexao = new SQLiteConnection(BancoDeDados.StringConexao))
            {
                conexao.Open();
                if (idSelecionado == 0)
                {
                    string sql = "INSERT INTO Laboratorios (Nome) VALUES (@nome)";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conexao))
                    {
                        cmd.Parameters.AddWithValue("@nome", txtNomeLab.Text.ToUpper());
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    string sql = "UPDATE Laboratorios SET Nome = @nome WHERE Id = @id";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conexao))
                    {
                        cmd.Parameters.AddWithValue("@nome", txtNomeLab.Text.ToUpper());
                        cmd.Parameters.AddWithValue("@id", idSelecionado);
                        cmd.ExecuteNonQuery();
                    }
                    idSelecionado = 0;
                }
            }

            txtNomeLab.Clear();
            CarregarLabs();
        }

        private void PrepararEdicao()
        {
            if (dgvLabs.SelectedRows.Count > 0)
            {
                idSelecionado = Convert.ToInt32(dgvLabs.SelectedRows[0].Cells["Id"].Value);
                txtNomeLab.Text = dgvLabs.SelectedRows[0].Cells["Nome"].Value.ToString();
            }
            else
            {
                MessageBox.Show("Selecione um laboratório na tabela para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ExcluirLab()
        {
            if (dgvLabs.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvLabs.SelectedRows[0].Cells["Id"].Value);

                using (SQLiteConnection conexao = new SQLiteConnection(BancoDeDados.StringConexao))
                {
                    conexao.Open();

                    string sqlVerifica = "SELECT COUNT(1) FROM Maquinas WHERE LabId = @id";
                    using (SQLiteCommand cmdVerifica = new SQLiteCommand(sqlVerifica, conexao))
                    {
                        cmdVerifica.Parameters.AddWithValue("@id", id);
                        if (Convert.ToInt32(cmdVerifica.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Este laboratório possui máquinas cadastradas e não pode ser excluído no momento. Para excluí-lo, você precisa primeiro remover os computadores associados a ele.", "Ação Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    if (MessageBox.Show("Tem certeza que deseja excluir este laboratório?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        string sqlDelete = "DELETE FROM Laboratorios WHERE Id = @id";
                        using (SQLiteCommand cmdDel = new SQLiteCommand(sqlDelete, conexao))
                        {
                            cmdDel.Parameters.AddWithValue("@id", id);
                            cmdDel.ExecuteNonQuery();
                            CarregarLabs();
                        }
                    }
                }
            }
        }
    }
}
