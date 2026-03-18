using AplicativoEscola;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CadastrodeUsuarios
{
    public partial class Login : Form
    {
        Conexao conexao = new Conexao();
        string sql;
        MySqlCommand comando;
        public Login()
        {
            InitializeComponent();
        }

        private void bntEntrar_Click(object sender, EventArgs e)
        {

            try
            {

                conexao.abrirConexao();
                sql = "SELECT * FROM professor WHERE usuario = @usuario AND senha = @senha";
                comando = new MySqlCommand(sql, conexao.conexao);
                // responsável por ler os dadeos retornados do banco de dadaos
                MySqlDataReader reader;
                // responsável por preeencher os dados retornados do banco de dados em um DataTable ou DataSet
                MySqlDataAdapter adapter = new MySqlDataAdapter();
                adapter.SelectCommand = comando;
                comando.Parameters.AddWithValue("@usuario", txtUsuario.Text);
                comando.Parameters.AddWithValue("@senha", txtSenha.Text);
                reader = comando.ExecuteReader();

                if (reader.HasRows)
                {

                
            
        

        private void llbCadastrar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //abrir tela de cadastro

        }
    }
}
