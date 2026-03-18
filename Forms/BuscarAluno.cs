using AplicativoEscola;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CadastrodeUsuarios
{
    public partial class BuscarAluno : Form
    {
        string nomeAluno;
        int idAluno;
        string dataNascimentoAluno;
        string nomeResponsavel;
        string dataNascimentoResponsavel;
        string telefoneResponsavel;
        string cpfResponsavel;

        public BuscarAluno()
        {
            InitializeComponent();
        }

        private void FormatarTopoTabela()
        {
            gridBusca.Columns[0].HeaderText = "Nome do Aluno";
            gridBusca.Columns[1].HeaderText = "Data de Nasc. Aluno";
            gridBusca.Columns[2].HeaderText = "Nome do Responsavel";
            gridBusca.Columns[3].HeaderText = "Data Nasc. Resp.";
            gridBusca.Columns[4].HeaderText = "Telefone";
            gridBusca.Columns[5].HeaderText = "CPF resp.";
            gridBusca.Columns[6].HeaderText = "Turmas";
            gridBusca.Columns[7].HeaderText = "Id Aluno";

        }

        private void gridBusca_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            nomeAluno = gridBusca.CurrentRow.Cells[0].Value.ToString();
            idAluno = int.Parse(gridBusca.CurrentRow.Cells[7].Value.ToString());
            dataNascimentoAluno = gridBusca.CurrentRow.Cells[1].Value.ToString();
            nomeResponsavel = gridBusca.CurrentRow.Cells[2].Value.ToString();
            dataNascimentoResponsavel = gridBusca.CurrentRow.Cells[3].Value.ToString();
            telefoneResponsavel = gridBusca.CurrentRow.Cells[4].Value.ToString();
            cpfResponsavel = gridBusca.CurrentRow.Cells[5].Value.ToString();
        }

        private void ListarAlunos()
        {
            try
            {
                Conexao.AbrirConexao();
                sql = "SELECT * FROM aluno ORDER BY nomeAluno ASC";
                comando = new MySqlCommand(sql, conexao.conexao);
                MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
                adapter.SelectCommand = comando;
                //NOVIDADES: DataTable é uma classe que representa uma tabela de dados em memória,
                //permitindo armazenar e manipular os dados retornados do banco de dados.
                DataTable tabela = new DataTable();
                adapter.Fill(tabela); // responsável por preencher a tabela com os dados retornados do banco de dados.
                gridBusca.DataSource = tabela; // responsavel por exibir os dados na grade de busca.
                conexao.FecharConexao();
                FormatarTopoTabela();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao listar alunos. Erro: " + ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Aluno alunoSelecionado = new Aluno(nomeAluno, dataNascimentoAluno, nomeResponsavel, dataNascimentoResponsavel, telefoneResponsavel, cpfResponsavel);
            alunoSelecionado._idAluno = idAluno;
            //Console.WriteLine("id do Aluno: " + alunoSelecionado._idAluno);
            frmAlterarAlunos editarAluno = new frmAlterarAlunos(alunoSelecionado);
            editarAluno.ShowDialog();
            editarAluno.Focus();
            editarAluno.Dispose();
            ListarAlunos();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Aluno alunoSelecionado = new Aluno(nomeAluno, dataNascimentoAluno, nomeResponsavel, daaNascimentoResponsavel, telefoneResponsavel, cpfResponsavel);


        }
    }
}
