using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace Interface_UI
{
    class Sis_DAL
    {        
        XML_DB_Info DB = XML_DB_Info.LoadFromFile("cfg.xml");
        Cryptography cry = new Cryptography();
        SqlConnection conexao = null;

        public string string_server()
        {
            DB.Pass = cry.Decrypt(DB.Pass);
            string server = @"Data Source=" + DB.Server + ";Initial Catalog=CL_DB;User Id=" + DB.User + ";pwd=" + DB.Pass;
            return server;
        }

        public string Checar_Versao()      // Não Utilizado
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT TOP 1 Versao FROM Sistema ORDER BY ID DESC" , conexao);
                string s = null;
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                    s = Convert.ToString(dados["Versao"]);
                }
                conexao.Close();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Gravar_Versao(string s)  // Não Utilizado
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("UPDATE Sistema SET Versao = @versao, DataAtualizacao = @data WHERE ID = 1", conexao);
                qrComando.Parameters.AddWithValue("@versao", s);
                qrComando.Parameters.AddWithValue("@data", DateTime.Now);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public string Verificar_Alerta_Versao() //Não Utilizado
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT Alerta_Versao FROM Sistema", conexao);
                string s = null;
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                    s = dados["Alerta_Versao"].ToString();
                }
                conexao.Close();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
    }
}
