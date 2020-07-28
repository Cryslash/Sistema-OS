using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace Interface_UI
{
    public partial class fLogin : Form
    {
        public fLogin()
        {
            InitializeComponent();
        }

        public string Criptografar_Md5Hash(string s)
        {
            MD5 md5hash = MD5.Create();
            byte[] data = md5hash.ComputeHash(Encoding.UTF8.GetBytes(s));
            StringBuilder sBuilder = new StringBuilder();

            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }
            return sBuilder.ToString();
        }

        //--------- Botões ---------\\
        private void btnLogar_Click(object sender, EventArgs e)
        {
            Modelo_Login mlogin = new Modelo_Login();
            Login_DAL acesso = new Login_DAL();

            if (acesso.conection_test() == false)
            {
                MessageBox.Show("Sem conexão com o banco de dados.");
               // fConnection con = new fConnection();
               // con.Show();
            }
            acesso = null;
            try
            {
                acesso = new Login_DAL();
                mlogin = acesso.Acesso_Login(tbNome.Text);
                
                if (tbNome.Text == mlogin.Nome && Criptografar_Md5Hash(tbSenha.Text) == mlogin.Senha)
                {
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Verifique as Informações.", "Mensagem do Sistema",
                                 MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch //(Exception erro)
            {
                fConnection con = new fConnection();
                con.Show();
                //   MessageBox.Show("Erro ao logar." + erro);
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //--------- Eventos ---------\\
        private void tbNome_Enter(object sender, EventArgs e)
        {
            if (tbNome.Text == "usuário")
            {
                tbNome.Text = "";
                tbNome.ForeColor = Color.FromArgb(51,51,51);
            }
        }

        private void tbNome_Leave(object sender, EventArgs e)
        {
            if (tbNome.Text == "")
            {
                tbNome.ForeColor = Color.FromArgb(156,152,157);
                tbNome.Text = "usuário";
            }
        }

        private void tbSenha_Enter(object sender, EventArgs e)
        {
            if (tbSenha.Text == "senha")
            {
                tbSenha.Font = new Font("Candara", 12, FontStyle.Regular);
                tbSenha.UseSystemPasswordChar = true;
                tbSenha.Text = "";
                tbSenha.ForeColor = Color.FromArgb(51,51,51);
            }
        }

        private void tbSenha_Leave(object sender, EventArgs e)
        {
            if (tbSenha.Text == "")
            {
                tbSenha.Font = new Font("Keep Calm Med", 12, FontStyle.Regular);
                tbSenha.UseSystemPasswordChar = false;                
                tbSenha.ForeColor = Color.FromArgb(156,152,157);
                tbSenha.Text = "senha";
            }
        }        

        private void fLogin_Load(object sender, EventArgs e)
        {
            btnLogar.Focus();
        }

        private void tbSenha_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogar.PerformClick();
            }
        }
    }        
}