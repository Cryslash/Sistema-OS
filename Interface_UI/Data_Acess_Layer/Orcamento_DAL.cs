using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace Interface_UI
{
    class Orcamento_DAL
    {        
        XML_DB_Info DB = XML_DB_Info.LoadFromFile("conexao.xml");
        Cryptography cry = new Cryptography();
        SqlConnection conexao = null;

        public string string_server()
        {
            DB.Pass = cry.Decrypt(DB.Pass);
            string server = @"Data Source=" + DB.Server + ";Initial Catalog=CL_DB;User Id=" + DB.User + ";pwd=" + DB.Pass;
            return server;
        }

        public Modelo_Cliente Dados_do_Cliente(int id)
        {
            try
            {
                string server = string_server();
                Modelo_Cliente modelo = new Modelo_Cliente();
                conexao = new SqlConnection(server);
                SqlCommand qrcomando = new SqlCommand("SELECT * FROM Clientes WHERE ID = @ID", conexao);
                qrcomando.Parameters.AddWithValue("@ID", id);
                conexao.Open();
                SqlDataReader dados = qrcomando.ExecuteReader();
                while (dados.Read())
                {
                    modelo.Nome = dados["Nome"].ToString();
                    modelo.Cpf = dados["CPF"].ToString();
                    modelo.Endereco = dados["Endereco"].ToString();
                    modelo.Bairro = dados["Bairro"].ToString();
                    modelo.Cidade = dados["Cidade"].ToString();
                    modelo.Estado = dados["Estado"].ToString();
                    modelo.Cep = dados["Cep"].ToString();
                    modelo.Cel = dados["Telefone1"].ToString();
                    modelo.Fone = dados["Telefone2"].ToString();
                    modelo.Email = dados["Email"].ToString();
                }
                conexao.Close();
                return modelo;
            }
            catch (Exception erro)
            {
                throw erro;
            }           
        }
        public void Atualizar_Orcamento(int id, string str)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrcomando = new SqlCommand("UPDATE OS SET Situacao = @STR, UltimaAlteracao = @DATA WHERE ID = @ID", conexao);
                qrcomando.Parameters.AddWithValue("@ID", id);
                qrcomando.Parameters.AddWithValue("@DATA", DateTime.Now);
                qrcomando.Parameters.AddWithValue("@STR", str);
                conexao.Open();
                qrcomando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            } 
        }
        public void Finalizar_Orcamento(int id, string str)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrcomando = new SqlCommand("UPDATE OS SET Situacao = @STR WHERE ID = @ID", conexao);
                qrcomando.Parameters.AddWithValue("@ID", id);                
                qrcomando.Parameters.AddWithValue("@STR", str);
                conexao.Open();
                qrcomando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Gravar_Aprovacao_Orcamento(int id)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrcomando = new SqlCommand("UPDATE OS SET AprovacaoOrcamento = @DATA WHERE ID = @ID", conexao);
                qrcomando.Parameters.AddWithValue("@DATA", DateTime.Now);
                qrcomando.Parameters.AddWithValue("@ID", id);
                conexao.Open();
                qrcomando.ExecuteNonQuery();
                conexao.Close();

            }
            catch (Exception erro)
            {
                throw erro;
            }
        }


    }
}
