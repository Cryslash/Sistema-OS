using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace Interface_UI
{
    class Clientes_DAL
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

        public void Gravar_Cliente(Modelo_Cliente cliente)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("INSERT INTO Clientes (Nome, CPF, Endereco," +
                          " Bairro, Cidade, Cep, Estado, Telefone1, Telefone2, Email, Data) " +
                          "Values (@nome, @cpf, @endereco, @bairro, @cidade,@cep, @estado, @fone, @cel, @email, @data)", conexao);
                qrComando.Parameters.AddWithValue("@nome", cliente.Nome);
                qrComando.Parameters.AddWithValue("@cpf", cliente.Cpf);
                qrComando.Parameters.AddWithValue("@endereco", cliente.Endereco);
                qrComando.Parameters.AddWithValue("@bairro", cliente.Bairro);
                qrComando.Parameters.AddWithValue("@cidade", cliente.Cidade);
                qrComando.Parameters.AddWithValue("@cep", cliente.Cep);
                qrComando.Parameters.AddWithValue("@estado", cliente.Estado);
                qrComando.Parameters.AddWithValue("@fone", cliente.Fone);
                qrComando.Parameters.AddWithValue("@cel", cliente.Cel);
                qrComando.Parameters.AddWithValue("@email", cliente.Email);
                qrComando.Parameters.AddWithValue("@data", cliente.Data);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public Modelo_Cliente Buscar_Id()
        {
            try
            {
                string server = string_server();
                Modelo_Cliente cliente = new Modelo_Cliente();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT TOP 1 ID FROM Clientes ORDER BY ID DESC", conexao);
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                    cliente.Id = Convert.ToInt32(dados["ID"]);
                }
                conexao.Close();
                return cliente;
            }
            catch (Exception erro)
            {

                throw erro;
            }           
        }

        public DataTable Listar_Clientes()
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT ID, Data, Nome, CPF, Endereco, Bairro, Cidade, Cep, Estado," +
                    " Telefone1, Telefone2, Email FROM Clientes WHERE EstaAtivo = 1", conexao);
                SqlDataAdapter data = new SqlDataAdapter();
                DataTable dtClientes = new DataTable();
                data.SelectCommand = qrComando;
                data.Fill(dtClientes);
                return dtClientes;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        
        public DataTable Pesquisar_Cliente(string nome)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                DataTable dtCliente = new DataTable();
                SqlCommand qrComando = new SqlCommand("SELECT ID, Data, Nome, CPF, Endereco, Bairro, Cidade, Cep, Estado," +
                    " Telefone1, Telefone2, Email FROM Clientes WHERE Nome LIKE '%'+@nome+'%' AND EstaAtivo = 1", conexao);
                qrComando.Parameters.AddWithValue("@nome", nome);
                SqlDataAdapter data = new SqlDataAdapter();
                data.SelectCommand = qrComando;
                data.Fill(dtCliente);
                return dtCliente;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public DataTable Pesquisar_Cliente_CPF(string cpf)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                DataTable dtCliente = new DataTable();
                SqlCommand qrComando = new SqlCommand("SELECT ID, Data, Nome, CPF, Endereco, Bairro, Cidade, Cep, Estado," +
                    " Telefone1, Telefone2, Email FROM Clientes WHERE CPF = @cpf AND EstaAtivo = 1", conexao);
                qrComando.Parameters.AddWithValue("@cpf", cpf);                            
                SqlDataAdapter data = new SqlDataAdapter();
                data.SelectCommand = qrComando;
                data.Fill(dtCliente);
                return dtCliente;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public DataTable Mostrar_NomeCliente_PorID(int id)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                DataTable tabela = new DataTable();
                SqlCommand qrComando = new SqlCommand("SELECT ID, Data, Nome, CPF, Endereco, Bairro, Cidade, Cep, Estado," +
                    " Telefone1, Telefone2, Email FROM Clientes WHERE ID = @id AND EstaAtivo = 1", conexao);
                qrComando.Parameters.AddWithValue("@id", id);
                SqlDataAdapter data = new SqlDataAdapter();
                data.SelectCommand = qrComando;
                data.Fill(tabela);
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Excluir_cliente(int id)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                //SqlCommand qrComando = new SqlCommand("DELETE FROM Clientes WHERE ID = @id", conexao);
                SqlCommand qrComando = new SqlCommand("UPDATE Clientes SET EstaAtivo = 0 WHERE ID= @id", conexao);
                qrComando.Parameters.AddWithValue("@id", id);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public Modelo_Cliente Editar_Cliente(Modelo_Cliente cliente)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("UPDATE Clientes SET Nome = @nome, CPF = @cpf, Endereco = @endereco, " +
                                     "Bairro = @bairro, Cidade = @cidade, Cep = @cep, Estado = @estado, Telefone1 = @fone, " +
                                     "Telefone2 = @cel, Email = @email, Data = @data WHERE ID = @id",conexao);
                qrComando.Parameters.AddWithValue("@nome",cliente.Nome);
                qrComando.Parameters.AddWithValue("@cpf",cliente.Cpf);
                qrComando.Parameters.AddWithValue("@endereco",cliente.Endereco);
                qrComando.Parameters.AddWithValue("@bairro",cliente.Bairro);
                qrComando.Parameters.AddWithValue("@cidade",cliente.Cidade);
                qrComando.Parameters.AddWithValue("@cep",cliente.Cep);
                qrComando.Parameters.AddWithValue("@estado",cliente.Estado);
                qrComando.Parameters.AddWithValue("@fone",cliente.Fone);
                qrComando.Parameters.AddWithValue("@cel",cliente.Cel);
                qrComando.Parameters.AddWithValue("@email",cliente.Email);
                qrComando.Parameters.AddWithValue("@data", cliente.Data);
                qrComando.Parameters.AddWithValue("@id", cliente.Id);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
                return cliente;                

            }
            catch (Exception erro)
            {
                throw erro;
            }
        }   
    }
}
