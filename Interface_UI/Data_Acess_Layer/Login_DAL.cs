using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;

namespace Interface_UI
{
    
    class Login_DAL
    {
        //string server = @"Data Source=.\SQLEXPRESS;Initial Catalog=CL_DB;User Id=sa;pwd=123";
        // A senha do Banco de dados(123) criptogravada é: "h3dNdLeE1Dw="(sem aspas)
        XML_DB_Info DB = XML_DB_Info.LoadFromFile("conexao.xml");
        Cryptography cry = new Cryptography();
        SqlConnection conexao = null;

        public string string_server()
        {
            DB.Pass = cry.Decrypt(DB.Pass);
            string server = @"Data Source=" + DB.Server + ";Initial Catalog=CL_DB;User Id=" + DB.User + ";pwd=" + DB.Pass;
            return server;
        }

        public bool conection_test()
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                conexao.Open();
                conexao.Close();
                return true;
            }
            catch
            {
                return false;                
            }
        }

        public Modelo_Login Acesso_Login(string nome)
        {
            try
            {
                string server = string_server();
                Modelo_Login info = new Modelo_Login();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT * FROM Acesso WHERE Usuario = @user", conexao);
                qrComando.Parameters.AddWithValue("@user", nome);
                conexao.Open();
                
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                    info.Nome = dados["Usuario"].ToString();
                    info.Senha = dados["Senha"].ToString();
                    info.Nivel = dados["Nivel"].ToString();
                }
                conexao.Close();
                return info;
            }
            catch(Exception erro)
            {
                throw erro;
            }
        }
    }
}
