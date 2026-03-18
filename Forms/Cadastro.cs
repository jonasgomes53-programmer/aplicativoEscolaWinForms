using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CadastrodeUsuarios
{
    public partial class Cadastro : Form
    {
        public string nome;
        public string dataNascimento;
        public string telefone;
        public string cidade;
        public string estado;
        public string usuario;
        public string cpf;

        public Cadastro()
        {
            InitializeComponent();
        }

        private void bntCadastro_Click(object sender, EventArgs e)
        {

        }
    }
}
