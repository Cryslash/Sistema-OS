using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Interface_UI
{
    public partial class fConnection : Form
    {
        public fConnection()
        {
            InitializeComponent();
        }

        private void btnSalvarConexao_Click(object sender, EventArgs e)
        {
            if (tbServerDB.Text != "" && tbUserDB.Text != "" && tbPassDB.Text != "")
            {
                XML_DB_Info gravar = new XML_DB_Info();
                XML_DB_Info xml = XML_DB_Info.LoadFromFile("cfg.xml");
                Cryptography cry = new Cryptography();

                gravar.Server = tbServerDB.Text;
                gravar.User = tbUserDB.Text;
                gravar.Pass = cry.Encrypt(tbPassDB.Text);
                gravar.Version = xml.Version;
                gravar.Date = xml.Date;
                gravar.NewVersion = xml.NewVersion;
                gravar.LogoPath = xml.LogoPath;
                gravar.Save("cfg.xml"); //conexão.xml
                MessageBox.Show("As Informações Foram Salvas.", "Aviso do Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Entre com as Informações de Conexão do Banco de Dados.", "Aviso do Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void fConnection_Load(object sender, EventArgs e)
        {
            XML_DB_Info DB = XML_DB_Info.LoadFromFile("cfg.xml");
          //  Cryptography cry = new Cryptography();
            tbServerDB.Text = DB.Server;
            tbUserDB.Text = DB.User;
          //  tbPassDB.Text = cry.Decrypt(DB.Pass);
        }
    }
}
