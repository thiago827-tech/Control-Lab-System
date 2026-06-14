using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing; // Necessário para a trava de tamanho (Size)
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppProfessor
{
    // Herda do FormBase
    public partial class FormMaquinas : FormBase
    {
        private bool modoCapturaAtivo = false; // Controla se o sistema está "escutando" a rede
        private UdpClient ouvinteCaptura;      // O "ouvido" que vai escutar a rede

        public FormMaquinas()
        {
            InitializeComponent();

            //  CONFIGURAÇÃO VISUAL (FormBase) 
            if (Cabecalho != null) Cabecalho.SendToBack();
            if (Titulo != null) this.Titulo.Text = "GERENCIAMENTO DE MAQUINAS";

            // Esconde o botão maximizar, remove bordas e centraliza
            if (btnMaximizar != null) btnMaximizar.Visible = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Load += (s, e) =>
            {
                CarregarLaboratorios();
                CarregarMaquinas();
            };

            btnAdicionar.Click += (s, e) => AdicionarMaquina();
            btnExcluir.Click += (s, e) => ExcluirMaquina();

            btnCaptura.Click += (s, e) => AlternarModoCaptura();
            btnVoltar.Click += (s, e) => this.Close();
        }

        // CONGELA O TAMANHO 
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Diz ao Windows que a janela não pode crescer nem diminuir
            this.MaximumSize = this.Size;
            this.MinimumSize = this.Size;
        }

        //  BLOQUEIA AS BORDAS PARA O MOUSE 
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

        private void CarregarLaboratorios()
        {
            using (SQLiteConnection conexao = new SQLiteConnection(BancoDeDados.StringConexao))
            {
                conexao.Open();
                string sql = "SELECT Nome FROM Laboratorios";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, conexao))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    cmbLaboratorio.Items.Clear();
                    while (reader.Read())
                    {
                        cmbLaboratorio.Items.Add(reader["Nome"].ToString());
                    }
                }
            }
            if (cmbLaboratorio.Items.Count > 0) cmbLaboratorio.SelectedIndex = 0;
        }

        private void CarregarMaquinas()
        {
            using (SQLiteConnection conexao = new SQLiteConnection(BancoDeDados.StringConexao))
            {
                conexao.Open();
                string sql = @"
                    SELECT m.Id, m.Hostname, m.EndMac, l.Nome as Laboratorio 
                    FROM Maquinas m 
                    JOIN Laboratorios l ON m.LabId = l.Id";

                using (SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conexao))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMaquinas.DataSource = dt;
                }
            }
        }

        private void AdicionarMaquina()
        {
            //  Remove espaços em branco antes/depois e força letras maiusculas
            string nomePc = txtNomePC.Text.Trim().ToUpper();
            string macAddress = txtMAC.Text.Trim().ToUpper();

            if (string.IsNullOrWhiteSpace(nomePc) || string.IsNullOrWhiteSpace(macAddress))
            {
                MessageBox.Show("Preencha o Nome do PC e o Endereço MAC!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // VALIDAÇÃO DE MAC ADDRESS 
            if (!System.Text.RegularExpressions.Regex.IsMatch(macAddress, @"^([0-9A-F]{2}[:-]){5}([0-9A-F]{2})$"))
            {
                MessageBox.Show("O Endereço MAC está em um formato inválido!\n\nPor favor, digite no formato correto.\nExemplo: A1:B2:C3:D4:E5:F6", "Formato Inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMAC.Focus();
                return;
            }

            // PADRONIZAÇÃO: Se o Admin digitou com traço (A1-B2...), converte para dois pontos (A1:B2...)
            macAddress = macAddress.Replace("-", ":");

            using (SQLiteConnection conexao = new SQLiteConnection(BancoDeDados.StringConexao))
            {
                conexao.Open();

                int labId = 0;
                string sqlBuscaLab = "SELECT Id FROM Laboratorios WHERE Nome = @nomeLab";
                using (SQLiteCommand cmdLab = new SQLiteCommand(sqlBuscaLab, conexao))
                {
                    cmdLab.Parameters.AddWithValue("@nomeLab", cmbLaboratorio.SelectedItem.ToString());
                    labId = Convert.ToInt32(cmdLab.ExecuteScalar());
                }

                string sqlVerifica = "SELECT COUNT(1) FROM Maquinas WHERE EndMac = @mac";
                using (SQLiteCommand cmdVerifica = new SQLiteCommand(sqlVerifica, conexao))
                {
                    cmdVerifica.Parameters.AddWithValue("@mac", macAddress);
                    if (Convert.ToInt32(cmdVerifica.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Este Endereço MAC já está cadastrado em alguma sala!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                string sqlInsert = "INSERT INTO Maquinas (Hostname, EndMac, LabId) VALUES (@nome, @mac, @labId)";
                using (SQLiteCommand cmd = new SQLiteCommand(sqlInsert, conexao))
                {
                    cmd.Parameters.AddWithValue("@nome", nomePc);
                    cmd.Parameters.AddWithValue("@mac", macAddress);
                    cmd.Parameters.AddWithValue("@labId", labId);
                    cmd.ExecuteNonQuery();

                    txtNomePC.Clear();
                    txtMAC.Clear();
                    CarregarMaquinas();
                }
            }
        }

        private void ExcluirMaquina()
        {
            if (dgvMaquinas.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvMaquinas.SelectedRows[0].Cells["Id"].Value);
                string pc = dgvMaquinas.SelectedRows[0].Cells["Hostname"].Value.ToString();

                if (MessageBox.Show($"Deseja excluir a máquina {pc}?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SQLiteConnection conexao = new SQLiteConnection(BancoDeDados.StringConexao))
                    {
                        conexao.Open();
                        using (SQLiteCommand cmd = new SQLiteCommand("DELETE FROM Maquinas WHERE Id = @id", conexao))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                            CarregarMaquinas();
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Selecione uma máquina na tabela para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // CAPTURA DE REDE 
        private void AlternarModoCaptura()
        {
            if (cmbLaboratorio.Items.Count == 0 || cmbLaboratorio.SelectedItem.ToString() == "Acesso Administrativo")
            {
                MessageBox.Show("Selecione um laboratório válido (Ex:LAB1) para vincular as máquinas!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!modoCapturaAtivo)
            {
                // NOVA TRAVA DE UX 
                var confirmacao = MessageBox.Show($"As máquinas encontradas na rede serão vinculadas permanentemente ao: {cmbLaboratorio.SelectedItem}\n\nÉ este o laboratório correto?", "Confirmação de Destino", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmacao == DialogResult.No)
                {
                    return; // Aborta a captura para ele poder trocar o laboratório 
                }

                // LIGA O MODO DE CAPTURA
                modoCapturaAtivo = true;
                btnCaptura.Text = "🔴 Parar Captura Automática";
                btnCaptura.BackColor = Color.LightCoral;
                cmbLaboratorio.Enabled = false;
                btnAdicionar.Enabled = false;

                // INICIA A ESCUTA DA REDE
                Task.Run(() => OuvirRedeParaCaptura());

                MessageBox.Show($"Modo de captura ativado para {cmbLaboratorio.SelectedItem}.", "Captura Iniciada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // DESLIGA O MODO DE CAPTURA
                modoCapturaAtivo = false;
                ouvinteCaptura?.Close(); // Desliga o Socket

                btnCaptura.Text = "Iniciar Captura Automática";
                btnCaptura.BackColor = Color.FromArgb(37, 99, 235);
                cmbLaboratorio.Enabled = true;
                btnAdicionar.Enabled = true;

                MessageBox.Show("Captura finalizada!", "Concluído", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private string NormalizarHostname(string hostname)
        {
            return string.IsNullOrWhiteSpace(hostname)
                ? ""
                : hostname.Trim().ToUpper();
        }

        private string NormalizarMac(string mac)
        {
            return string.IsNullOrWhiteSpace(mac)
                ? ""
                : mac.Trim().ToUpper().Replace("-", ":");
        }

        private async void OuvirRedeParaCaptura()
        {
            try
            {
                ouvinteCaptura = new UdpClient(5001);

                while (modoCapturaAtivo)
                {
                    var resultado = await ouvinteCaptura.ReceiveAsync();
                    string mensagem = Encoding.UTF8.GetString(resultado.Buffer);

                    // Formato:
                    // QUEM_E_O_PROFESSOR|NOME_DO_PC|MAC_ADDRESS
                    //
                    // Durante a captura automática, aproveitamos esse pedido do aluno
                    // para cadastrar a máquina no laboratório selecionado.
                    if (mensagem.StartsWith("QUEM_E_O_PROFESSOR|"))
                    {
                        string[] partes = mensagem.Split('|');

                        if (partes.Length >= 3)
                        {
                            string nomePC = NormalizarHostname(partes[1]);
                            string macPC = NormalizarMac(partes[2]);

                            this.Invoke((MethodInvoker)delegate
                            {
                                SalvarMaquinaCapturada(nomePC, macPC);
                            });
                        }
                    }
                    else if (mensagem.StartsWith("CAPTURA|"))
                    {
                        string[] partes = mensagem.Split('|');

                        if (partes.Length >= 3)
                        {
                            string nomePC = NormalizarHostname(partes[1]);
                            string macPC = NormalizarMac(partes[2]);

                            this.Invoke((MethodInvoker)delegate
                            {
                                SalvarMaquinaCapturada(nomePC, macPC);
                            });
                        }
                    }
                }
            }
            catch
            {
                // Ignora o erro natural que acontece quando a captura é parada
                // e o socket UDP é fechado manualmente.
            }
        }

        private void SalvarMaquinaCapturada(string nome, string mac)
        {
            nome = NormalizarHostname(nome);
            mac = NormalizarMac(mac);

            if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(mac) || mac == "DESCONHECIDO")
            {
                return;
            }

            using (SQLiteConnection conexao = new SQLiteConnection(BancoDeDados.StringConexao))
            {
                conexao.Open();

                // Verifica se essa máquina já existe no banco pelo MAC.
                // O MAC é único, então uma mesma máquina não deve ser cadastrada em dois laboratórios.
                string sqlVerifica = "SELECT COUNT(1) FROM Maquinas WHERE EndMac = @mac";

                using (SQLiteCommand cmdVerifica = new SQLiteCommand(sqlVerifica, conexao))
                {
                    cmdVerifica.Parameters.AddWithValue("@mac", mac);

                    if (Convert.ToInt32(cmdVerifica.ExecuteScalar()) > 0)
                    {
                        return;
                    }
                }

                int labId = 0;

                string sqlLab = "SELECT Id FROM Laboratorios WHERE Nome = @nomeLab";

                using (SQLiteCommand cmdLab = new SQLiteCommand(sqlLab, conexao))
                {
                    cmdLab.Parameters.AddWithValue("@nomeLab", cmbLaboratorio.SelectedItem.ToString());
                    labId = Convert.ToInt32(cmdLab.ExecuteScalar());
                }

                string sqlInsert = "INSERT INTO Maquinas (Hostname, EndMac, LabId) VALUES (@nome, @mac, @labId)";

                using (SQLiteCommand cmd = new SQLiteCommand(sqlInsert, conexao))
                {
                    cmd.Parameters.AddWithValue("@nome", nome);
                    cmd.Parameters.AddWithValue("@mac", mac);
                    cmd.Parameters.AddWithValue("@labId", labId);
                    cmd.ExecuteNonQuery();
                }

                CarregarMaquinas();
            }
        }
        private void btnGerenciarLabs_Click(object sender, EventArgs e)
        {
            FormLaboratorios telaLabs = new FormLaboratorios();

            telaLabs.StartPosition = FormStartPosition.Manual;
            telaLabs.Location = this.Location;

            this.Hide();
            telaLabs.ShowDialog();

            this.Show();
            CarregarLaboratorios();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Se o Admin fechar a tela sem desligar a captura
            //a liberação da porta é forçada
            try { ouvinteCaptura?.Close(); } catch { }
            base.OnFormClosing(e);
        }
    }
}
