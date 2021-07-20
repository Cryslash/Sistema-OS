using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace Interface_UI
{
    class Cfg_DAL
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

        // Usuários
        public void Gravar_Usuario(Modelo_Login modelo)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("INSERT INTO Acesso (Usuario,Senha,Nivel,DataCriacao)" +
                                                      " VALUES(@user,@pass,@nivel,@data) ",conexao);
                qrComando.Parameters.AddWithValue("@user", modelo.Nome);
                qrComando.Parameters.AddWithValue("@pass", modelo.Senha);
                qrComando.Parameters.AddWithValue("@nivel", modelo.Nivel);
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

        public bool Usuario_Indisponivel(string s) //Retorna true para Usuário indisponivel.
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT 'Usuario' FROM Acesso WHERE Usuario = @user AND EstaAtivo = 1", conexao);
                qrComando.Parameters.AddWithValue("@user", s);
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                int num = 0;
                while (dados.Read())
                {
                    num++;
                }
                conexao.Close();
                if (num == 0)
                {
                    return false;
                }
                else
                {
                    return true;
                }                
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Atualizar_Senha_Usuario(Modelo_Login modelo)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("UPDATE Acesso SET Senha = @pass WHERE Usuario = @user", conexao);
                qrComando.Parameters.AddWithValue("@pass", modelo.Senha);
                qrComando.Parameters.AddWithValue("@user", modelo.Nome);                
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Atualizar_Nivel_Usuario(Modelo_Login modelo)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("UPDATE Acesso SET Nivel = @nivel WHERE Usuario = @user", conexao);                
                qrComando.Parameters.AddWithValue("@user", modelo.Nome);
                qrComando.Parameters.AddWithValue("@nivel", modelo.Nivel);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
     
        public DataTable Encher_Usuario()
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                DataTable tabela = new DataTable();
                SqlCommand qrComando = new SqlCommand("SELECT Usuario FROM Acesso WHERE EstaAtivo = 1 Order By " +
                    "CASE WHEN Nivel = 'A' THEN 1 WHEN Nivel = 'T' THEN 2 WHEN Nivel = 'P' THEN 3 END", conexao); //WHERE Nivel = 'P'
                SqlDataAdapter dados = new SqlDataAdapter();
                conexao.Open();
                dados.SelectCommand = qrComando;
                dados.Fill(tabela);
                conexao.Close();
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Apagar_Usuario(string s)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                // SqlCommand qrComando = new SqlCommand("DELETE FROM Acesso WHERE Usuario = @user", conexao);
                SqlCommand qrComando = new SqlCommand("UPDATE Acesso SET EstaAtivo = 0 WHERE Usuario = @user", conexao);
                qrComando.Parameters.AddWithValue("@user", s);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        // Serviços
        public DataTable Encher_Tabela_Servicos()
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT s.ID as 'Cód.', s.Servico as 'Serviço', s.Valor, c.Categoria " +
                    "FROM Servicos s, Categoria c WHERE c.ID = s.CategoriaID AND s.EstaAtivo = 1", conexao);
                DataTable tabela = new DataTable();
                SqlDataAdapter dados = new SqlDataAdapter();
                dados.SelectCommand = qrComando;
                conexao.Open();
                dados.Fill(tabela);
                conexao.Close();
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string[] Encher_cbCategoria()
        {
            try
            {
                string server = string_server();
                string[] servicos = new string[1];
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT Categoria FROM Categoria WHERE EstaAtivo = 1", conexao);
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                  servicos = servicos.Concat(new string[] { dados["Categoria"].ToString() }).ToArray();
                }
                return servicos;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public int Buscar_Servico_ID()
        {
            try
            {
                string server = string_server();
                int id = new int(); 
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT TOP 1 ID FROM Servicos ORDER BY ID DESC", conexao);
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                    id = Convert.ToInt32(dados["ID"]);
                }
                conexao.Close();
                return id;
            }
            catch (Exception erro)
            {

                throw erro;
            }
        }
        public void Gravar_Servico(Modelo_Servico modelo)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("INSERT INTO Servicos (ID, Servico, Valor, CategoriaID) " + 
                    "VALUES(@id, @servico, @valor, @cat)", conexao);
                qrComando.Parameters.AddWithValue("@id", modelo.Id);
                qrComando.Parameters.AddWithValue("@servico", modelo.Servico);
                qrComando.Parameters.AddWithValue("@valor", modelo.Valor);
                qrComando.Parameters.AddWithValue("@cat", modelo.Categoria);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {

                throw erro;
            }
        }
        public void Atualizar_Servico(Modelo_Servico modelo)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("UPDATE Servicos SET Servico = @servico, Valor = @valor, " +
                    "CategoriaID = @cat WHERE ID = @id ", conexao);
                qrComando.Parameters.AddWithValue("@servico", modelo.Servico);
                qrComando.Parameters.AddWithValue("@valor", modelo.Valor);
                qrComando.Parameters.AddWithValue("@cat", modelo.Categoria);
                qrComando.Parameters.AddWithValue("@id", modelo.Id);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }            
        }
        public void Apagar_Servico(int id)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                //SqlCommand qrComando = new SqlCommand("DELETE FROM Servicos WHERE ID = @id ", conexao);
                SqlCommand qrComando = new SqlCommand("UPDATE Servicos SET EstaAtivo = 0 WHERE ID = @id ", conexao);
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
        // Peças
        public DataTable Encher_Tabela_Itens()
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT i.ID as 'Cód.', i.Item as 'Peça', i.Marca, i.Modelo, i.Valor, c.Categoria " +
                    "FROM Itens i, Categoria c WHERE c.ID = i.CategoriaID AND i.EstaAtivo = 1", conexao);
                DataTable tabela = new DataTable();
                SqlDataAdapter dados = new SqlDataAdapter();
                dados.SelectCommand = qrComando;
                conexao.Open();
                dados.Fill(tabela);
                conexao.Close();
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string[] Encher_cbCategoriaItem()
        {
            try
            {
                string server = string_server();
                string[] servicos = new string[1];
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT Categoria FROM Categoria WHERE EstaAtivo = 1", conexao);
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                    servicos = servicos.Concat(new string[] { dados["Categoria"].ToString() }).ToArray();
                }
                return servicos;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public int Buscar_Item_ID()
        {
            try
            {
                string server = string_server();
                int id = new int();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT TOP 1 ID FROM Itens ORDER BY ID DESC", conexao);
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                    id = Convert.ToInt32(dados["ID"]);
                }
                conexao.Close();
                return id;
            }
            catch (Exception erro)
            {

                throw erro;
            }
        }
        public void Gravar_Item(Modelo_Item modelo)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("INSERT INTO Itens (ID, Item, Marca, Modelo, Valor, CategoriaID) " +
                    "VALUES(@id, @item, @marca, @modelo, @valor, @cat)", conexao);
                qrComando.Parameters.AddWithValue("@id", modelo.Id);
                qrComando.Parameters.AddWithValue("@item", modelo.Item);
                qrComando.Parameters.AddWithValue("@marca", modelo.Marca);
                qrComando.Parameters.AddWithValue("@modelo", modelo.Modelo);    
                qrComando.Parameters.AddWithValue("@valor", modelo.Valor);
                qrComando.Parameters.AddWithValue("@cat", modelo.Categoria);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {

                throw erro;
            }
        }
        public void Atualizar_Item(Modelo_Item modelo)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("UPDATE Itens SET Item = @item, Marca = @marca, Modelo = @modelo, Valor = @valor, " +
                    "CategoriaID = @cat WHERE ID = @id ", conexao);
                qrComando.Parameters.AddWithValue("@item", modelo.Item);
                qrComando.Parameters.AddWithValue("@marca", modelo.Marca);
                qrComando.Parameters.AddWithValue("@modelo", modelo.Modelo);
                qrComando.Parameters.AddWithValue("@valor", modelo.Valor);
                qrComando.Parameters.AddWithValue("@cat", modelo.Categoria);
                qrComando.Parameters.AddWithValue("@id", modelo.Id);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Apagar_Item(int id)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                //SqlCommand qrComando = new SqlCommand("DELETE FROM Itens WHERE ID = @id ", conexao);
                SqlCommand qrComando = new SqlCommand("UPDATE Itens SET EstaAtivo = 0 WHERE ID = @id ", conexao);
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
        // Categoria
        public int Buscar_Categoria_ID()
        {
            try
            {
                string server = string_server();
                int id = new int();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT TOP 1 ID FROM Categoria ORDER BY ID DESC", conexao);
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                    id = Convert.ToInt32(dados["ID"]);
                }
                conexao.Close();
                return id;
            }
            catch (Exception erro)
            {

                throw erro;
            }
        }
        public DataTable Encher_Tabela_Categoria()
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT ID as 'Cód.', Categoria, ChkList as 'CheckList' FROM Categoria " +
                    "WHERE ID > 0 AND EstaAtivo = 1", conexao);
                DataTable tabela = new DataTable();
                SqlDataAdapter dados = new SqlDataAdapter();
                dados.SelectCommand = qrComando;
                conexao.Open();
                dados.Fill(tabela);
                conexao.Close();
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Gravar_Categoria(Modelo_Categoria modelo)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("INSERT INTO Categoria (ID, Categoria, ChkList) " +
                    "VALUES(@id, @categoria, @chklist)", conexao);
                qrComando.Parameters.AddWithValue("@id", modelo.ID);
                qrComando.Parameters.AddWithValue("@categoria", modelo.Categoria);
                qrComando.Parameters.AddWithValue("@chklist", modelo.ChkList);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Atualizar_Categoria(Modelo_Categoria modelo)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("UPDATE Categoria SET Categoria = @categoria, ChkList = @chklist WHERE ID = @id ", conexao);
                qrComando.Parameters.AddWithValue("@categoria", modelo.Categoria);
                qrComando.Parameters.AddWithValue("@chklist", modelo.ChkList);
                qrComando.Parameters.AddWithValue("@id", modelo.ID);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Apagar_Categoria(int id)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                // SqlCommand qrComando = new SqlCommand("DELETE FROM Categoria WHERE ID = @id ", conexao);
                SqlCommand qrComando = new SqlCommand("UPDATE Categoria SET EstaAtivo = 0 WHERE ID = @id ", conexao);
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
        public int Buscar_Categoria(string cat)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                int id = new int();
                SqlCommand qrComando = new SqlCommand("SELECT ID FROM Categoria WHERE Categoria = @cat  ", conexao);
                qrComando.Parameters.AddWithValue("@cat", cat);
                conexao.Open();
                SqlDataReader reader = qrComando.ExecuteReader();
                while (reader.Read())
                {
                    id = Convert.ToInt32(reader["ID"]);
                }
                conexao.Close();
                return id;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        //Dados da Empresa
        public void Atualizar_Dados(Modelo_Dados_Empresa dados)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("UPDATE Dados SET Nome = @nome, Endereco_1 = @end1, Endereco_2 = @end2, Telefone = @tel," +
                //    " Email = @email, Lema = @lema, Logo = @logo, Clausulas = @clau WHERE ID = 1", conexao);
                    " Email = @email, Lema = @lema, Clausulas = @clau WHERE ID = 1", conexao);
                qrComando.Parameters.AddWithValue("@nome", dados.Nome);
                qrComando.Parameters.AddWithValue("@end1", dados.Endereco_1);
                qrComando.Parameters.AddWithValue("@end2", dados.Endereco_2);
                qrComando.Parameters.AddWithValue("@tel", dados.Telefone);
                qrComando.Parameters.AddWithValue("@email", dados.Email);
                qrComando.Parameters.AddWithValue("@lema", dados.Lema);
               // qrComando.Parameters.AddWithValue("@logo", dados.Logo);
                qrComando.Parameters.AddWithValue("@clau", dados.Clausulas);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public Modelo_Dados_Empresa Buscar_Dados()
        {
            try
            {
                string server = string_server();
                Modelo_Dados_Empresa dados = new Modelo_Dados_Empresa();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT * FROM Dados", conexao);
                conexao.Open();
                SqlDataReader reader = qrComando.ExecuteReader();
                while (reader.Read())
                {
                    dados.Nome = Convert.ToString(reader["Nome"]);
                    dados.Endereco_1 = Convert.ToString(reader["Endereco_1"]);
                    dados.Endereco_2 = Convert.ToString(reader["Endereco_2"]);
                    dados.Telefone = Convert.ToString(reader["Telefone"]);
                    dados.Email = Convert.ToString(reader["Email"]);
                    dados.Lema = Convert.ToString(reader["Lema"]);
                 //   dados.Logo = Convert.ToString(reader["Logo"]);
                    dados.Clausulas = Convert.ToString(reader["Clausulas"]);
                }
                conexao.Close();
                return dados;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        // Registro
        public void Gravar_Registro(string key, string days, DateTime date)
        {
            try
            {                
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("UPDATE Sistema SET Serial_Key = @key, DataExpiracao = @days, DataAtivacao = @date WHERE ID = 1", conexao);
                qrComando.Parameters.AddWithValue("@key", key);
                qrComando.Parameters.AddWithValue("@days", days);
                qrComando.Parameters.AddWithValue("@date", cry.Encrypt(Convert.ToString(date)));
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public string Ler_Registro()
        {
            try
            {
                string server = string_server();
                string key = null;
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT Serial_Key FROM Sistema WHERE ID = 1", conexao);
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                    key = Convert.ToString(dados["Serial_Key"]);
                }
                conexao.Close();
                return key;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public string Ler_Periodo()
        {
            try
            {
                string server = string_server();
                string data = null;
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT DataExpiracao FROM Sistema WHERE ID = 1",conexao);
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                    data = Convert.ToString(dados["DataExpiracao"]);
                }
                conexao.Close();
                return data;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public DateTime Ler_Data_Ativacao()
        {
            try
            {
                string server = string_server();
                DateTime date = new DateTime();                
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT DataAtivacao FROM Sistema WHERE ID = 1", conexao);
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                    string convert = cry.Decrypt(Convert.ToString(dados["DataAtivacao"]));
                    date = Convert.ToDateTime(convert);
                }
                conexao.Close();
                return date;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public string Ler_HardwareID()
        {
            try
            {
                string server = string_server();
                string HID= default(string);
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT HardwareID FROM Sistema WHERE ID = 1", conexao);
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                    HID = dados["HardwareID"].ToString();
                }
                conexao.Close();
                return HID;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Gravar_HardwareID(string HID)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("UPDATE Sistema SET HardwareID = @hid WHERE ID = 1 ", conexao);
                qrComando.Parameters.AddWithValue("@hid", HID);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }    
        }

        // Enviar Email
        public string[] Buscar_Conta_Email()
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                string[] info = new string[4];
                SqlCommand qrComando = new SqlCommand("SELECT Email_Conta, Email_Senha, Email_Titulo, Email_Mensagem FROM Sistema WHERE ID = 1", conexao);
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                    string senha = Convert.ToString(dados["Email_Senha"]);
                    if (Convert.ToString(dados["Email_Senha"]) == string.Empty)
                    {
                        senha = string.Empty;
                    }
                    info = new string[] { Convert.ToString(dados["Email_Conta"]), Convert.ToString(dados["Email_Senha"]), Convert.ToString(dados["Email_Titulo"]),
                        Convert.ToString(dados["Email_Mensagem"])};
                }
                conexao.Close();
                return info;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Gravar_Conta_Email(string[] args)
        {
            try
            {
                string server = string_server();
                string[] s = new string[4];
                s = args;
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("UPDATE Sistema SET Email_Conta = @email, Email_Senha = @senha, Email_Titulo = @titulo, Email_Mensagem = @msg" +
                    " WHERE ID = 1", conexao);
                qrComando.Parameters.AddWithValue("email", args[0]);
                qrComando.Parameters.AddWithValue("senha", args[1]);
                qrComando.Parameters.AddWithValue("titulo", args[2]);
                qrComando.Parameters.AddWithValue("msg", args[3]);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }       

    }
}
