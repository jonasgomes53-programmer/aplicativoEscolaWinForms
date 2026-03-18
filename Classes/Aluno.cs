using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AplicativoEscola
{
    public class Aluno  
    {
        public string nomeAluno { get; set; }
        public string dataNascimentoAluno { get; set; }
        public string nomeResponsavel { get; set; }
        public string dataNascimentoResponsavel { get; set; }
        public string turmas { get; set; }
        public string _idAluno { get; set; }
        public string _telefoneResponsavel { get; set; }
        public string _cpfResponsavel { get; set; }

        Conexao conexao = new Conexao();
        string sql;
        MySqlCommand comando;

        public Aluno (string nomeAlunofrm, string dataNascimentoAlunofrm, string nomeResponsavelfrm, string dataNascimentoResponsavelfrm, string turmasfrm, string _idAlunofrm, string _telefoneResponsavelfrm, string _cpfResponsavelfrm)
        {

            nomeAluno = nomeAlunofrm;
            dataNascimentoAluno = dataNascimentoAlunofrm;
            nomeResponsavel = nomeResponsavelfrm;
            dataNascimentoResponsavel = dataNascimentoResponsavelfrm;
            turmas = turmasfrm;
            _idAluno = _idAlunofrm;
            _telefoneResponsavel = _telefoneResponsavelfrm;
            _cpfResponsavel = _cpfResponsavelfrm;

        }


        public void CadastrarAluno()
        {
            try
            {
                conexao.abrirConexao();
                sql = "INSERT INTO Aluno (nomeAluno, dataNascimentoAluno, nomeResponsavel, dataNascimentoResponsavel, turmas, _idAluno, _telefoneResponsavel, _cpfResponsavel) VALUES (@nomeAluno, @dataNascimentoAluno, @nomeResponsavel, @dataNascimentoResponsavel, @turmas, @_idAluno, @_telefoneResponsavel, @_cpfResponsavel)";
                comando = new MySqlCommand(sql, conexao.conexao);
                comando.Parameters.AddWithValue("@nomeAluno", nomeAluno);
                comando.Parameters.AddWithValue("@dataNascimentoAluno", dataNascimentoAluno);
                comando.Parameters.AddWithValue("@nomeResponsavel", nomeResponsavel);
                comando.Parameters.AddWithValue("@dataNascimentoResponsavel", dataNascimentoResponsavel);
                comando.Parameters.AddWithValue("@turmas", turmas);
                comando.Parameters.AddWithValue("@_idAluno", _idAluno);
                comando.Parameters.AddWithValue("@_telefoneResponsavel", _telefoneResponsavel);
                comando.Parameters.AddWithValue("@_cpfResponsavel", _cpfResponsavel);
                comando.ExecuteNonQuery();
                MessageBox.Show("Aluno cadastrado com sucesso!");
                conexao.fecharConexao();

                //se der erro usar o .hide para esconder a tela cadastro e depois o .dispose para desocupar escpaço na memória
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar Aluno. Erro: " + ex.Message);
            }

        }
    }
}
