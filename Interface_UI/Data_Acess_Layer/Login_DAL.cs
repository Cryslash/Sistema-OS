using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;

namespace Interface_UI
{
    
    class Login_DAL
    {
        string server = @"Data Source=.\SQLEXPRESS;Initial Catalog=CL_DB;User Id=sa;pwd=123";
        SqlConnection conexao = null;
        
        public Modelo_Login Acesso_Login(string nome)
        {
            try
            {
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
