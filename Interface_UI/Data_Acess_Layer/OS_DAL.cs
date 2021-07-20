using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace Interface_UI
{
    class OS_DAL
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

        public int Buscar_Num_OS()
        {
            try
            {
                int ID = new int();
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT TOP 1 ID FROM OS ORDER BY ID DESC", conexao);
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                    ID = Convert.ToInt32(dados["ID"]);
                }
                conexao.Close();
                return ID;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Pesquisar_OS(int i)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                DataTable tabela = new DataTable();
                SqlCommand qrComando = new SqlCommand("SELECT os.ID as 'Cod.', os.DataAbertura as 'Data/Hora', c.Nome, " +
                                                      "e.Equipamento, e.ObsIniciais as 'Observações Iniciais', os.Situacao as 'Situação' " +
                                                      "FROM Equipamentos e, OS os, Clientes c " +
                                                      "WHERE e.OSID = os.ID AND c.ID = os.ClienteId AND os.ID = @id ", conexao);
                qrComando.Parameters.AddWithValue("@id", i);
                SqlDataAdapter data = new SqlDataAdapter();
                conexao.Open();
                data.SelectCommand = qrComando;
                data.Fill(tabela);
                conexao.Close();
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Servicos(int cat)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                DataTable tabela = new DataTable();
                SqlCommand qrComando = new SqlCommand("SELECT ID, Servico, Valor FROM Servicos s " +
                    "WHERE CategoriaID = @cat OR CategoriaID = 0 AND EstaAtivo = 1", conexao);
                qrComando.Parameters.AddWithValue("@cat", cat);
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
        public DataTable Itens(int cat)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                DataTable tabela = new DataTable();
                SqlCommand qrComando = new SqlCommand("SELECT ID, Item, Marca, Modelo, Valor FROM Itens " +
                    "WHERE CategoriaID = @cat OR CategoriaID = 0 AND EstaAtivo = 1", conexao);
                qrComando.Parameters.AddWithValue("@cat", cat);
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

        public DataTable Categorias()
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                DataTable tabela = new DataTable();
                SqlCommand qrComando = new SqlCommand("SELECT ID, Categoria, ChkList FROM Categoria WHERE ID > 0 AND EstaAtivo = 1", conexao);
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
        public string Categoria_Por_Nome(string nome)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                string s = "";
                SqlCommand qrComando = new SqlCommand("SELECT ChkList FROM Categoria WHERE Categoria = @categoria AND EstaAtivo = 1", conexao);
                qrComando.Parameters.AddWithValue("@categoria", nome);
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while(dados.Read())
                {
                    s = dados["ChkList"].ToString();
                }                
                conexao.Close();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Buscar_Servico_Por_ID(int id)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                DataTable tabela = new DataTable();
                SqlCommand qrComando = new SqlCommand("SELECT ID as 'Cód. S', Servico, Valor FROM Servicos WHERE ID = @id", conexao);
                qrComando.Parameters.AddWithValue("@id", id);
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
        public DataTable Buscar_Item_Por_ID(int id)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                DataTable tabela = new DataTable();
                SqlCommand qrComando = new SqlCommand("SELECT ID as 'Cód. P', Item, Marca, Modelo, Valor FROM Itens WHERE ID = @id", conexao);
                qrComando.Parameters.AddWithValue("@id", id);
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
        public void Gravar_OS(Modelo_OS OS)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("INSERT INTO OS (ClienteId, Atendente, DataAbertura, Situacao) " +
                                                      "VALUES (@cliente,@atendente,@data,@situacao)", conexao);
                qrComando.Parameters.AddWithValue("@cliente", OS.ClienteID);
                qrComando.Parameters.AddWithValue("@atendente", OS.Atendente);
                qrComando.Parameters.AddWithValue("@data", OS.Data);
                qrComando.Parameters.AddWithValue("@situacao", OS.Situacao);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }            
        }
        public void Gravar_Equipamento(Modelo_Equipamento equipamento)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("INSERT INTO Equipamentos (Equipamento, Marca,  " +
                                                      "Modelo, SN, ObsIniciais, ChkList, OSID) VALUES( @equip, " +
                                                      "@marca, @modelo, @SN, @Obs, @chkl, @osid)", conexao);
                qrComando.Parameters.AddWithValue("@equip", equipamento.Nome);
                qrComando.Parameters.AddWithValue("@marca", equipamento.Marca);
                qrComando.Parameters.AddWithValue("@modelo", equipamento.Modelo);
                qrComando.Parameters.AddWithValue("@SN", equipamento.Serial);
                qrComando.Parameters.AddWithValue("@obs", equipamento.OBS);
                qrComando.Parameters.AddWithValue("@chkl", equipamento.ChkList);
                qrComando.Parameters.AddWithValue("@osid", equipamento.OSID);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }

        }
        public int Resumo_Aberto()
        {
            try
            {
                string server = string_server();
                int i = 0;
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT os.ID, os.DataAbertura, e.Equipamento, e.ObsIniciais, os.Situacao " +
                                                      "FROM Equipamentos e, OS os " +
                                                      "WHERE e.OSID = os.ID AND Situacao = 'Aberto' " +
                                                      "ORDER BY DataAbertura ASC ", conexao);
                DataTable dtResumo = new DataTable();
                SqlDataAdapter dados = new SqlDataAdapter();
                dados.SelectCommand = qrComando;
                conexao.Open();
                dados.Fill(dtResumo);
                foreach (DataRow row in dtResumo.Rows)
                {
                    i = i + 1;                    
                }                
                conexao.Close();
                return i;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public int Resumo_Aguardando_Aprovacao()
        {
            try
            {
                string server = string_server();
                int i = 0;
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT os.ID, os.DataAbertura, e.Equipamento, e.ObsIniciais, os.Situacao " +
                                                      "FROM Equipamentos e, OS os " +
                                                      "WHERE e.OSID = os.ID AND Situacao = 'Aguardando Aprovação' " +
                                                      "ORDER BY DataAbertura ASC ", conexao);
                DataTable dtResumo = new DataTable();
                SqlDataAdapter dados = new SqlDataAdapter();
                dados.SelectCommand = qrComando;
                conexao.Open();
                dados.Fill(dtResumo);
                foreach (DataRow row in dtResumo.Rows)
                {
                    i = i + 1;
                }
                conexao.Close();
                return i;
            }
            catch (Exception erro)
            {

                throw erro;
            }
        }
        public int Resumo_Orcamento_Aprovado()
        {
            try
            {
                string server = string_server();
                int i = 0;
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT os.ID, os.DataAbertura, e.Equipamento, e.ObsIniciais, os.Situacao " +
                                                      "FROM Equipamentos e, OS os " +
                                                      "WHERE e.OSID = os.ID AND Situacao = 'Orçamento Aprovado' " +
                                                      "ORDER BY DataAbertura ASC ", conexao);
                DataTable dtResumo = new DataTable();
                SqlDataAdapter dados = new SqlDataAdapter();
                dados.SelectCommand = qrComando;
                conexao.Open();
                dados.Fill(dtResumo);
                foreach (DataRow row in dtResumo.Rows)
                {
                    i = i + 1;
                }
                conexao.Close();
                return i;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public int Resumo_A_Retirar()
        {
            try
            {
                string server = string_server();
                int i = 0;
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT os.ID, os.DataAbertura, e.Equipamento, e.ObsIniciais, os.Situacao " +
                                                      "FROM Equipamentos e, OS os " +
                                                      "WHERE e.OSID = os.ID AND Situacao = 'Concluído - A Retirar' " +
                                                      "ORDER BY DataAbertura ASC ", conexao);
                DataTable dtResumo = new DataTable();
                SqlDataAdapter dados = new SqlDataAdapter();
                dados.SelectCommand = qrComando;
                conexao.Open();
                dados.Fill(dtResumo);
                foreach (DataRow row in dtResumo.Rows)
                {
                    i = i + 1;
                }
                conexao.Close();
                return i;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public int Resumo_Em_Conserto()
        {
            try
            {
                string server = string_server();
                int i = 0;
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT os.ID, os.DataAbertura, e.Equipamento, e.ObsIniciais, os.Situacao " +
                                                      "FROM Equipamentos e, OS os " +
                                                      "WHERE e.OSID = os.ID AND Situacao IN ('Sendo Executado', " +
                                                      "'Serviço Parado', 'Aguardando Peças') " +
                                                      "ORDER BY DataAbertura ASC ", conexao);
                DataTable dtResumo = new DataTable();
                SqlDataAdapter dados = new SqlDataAdapter();
                dados.SelectCommand = qrComando;
                conexao.Open();
                dados.Fill(dtResumo);

                foreach (DataRow row in dtResumo.Rows)
                {
                    i = i + 1;
                }
                conexao.Close();
                return i;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Encher_Tabela_Resumo()
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT os.ID as 'Cod.', os.DataAbertura as 'Data/Hora', c.Nome, " +
                                                      "e.Equipamento, e.ObsIniciais as 'Observações Iniciais', os.Situacao as 'Situação' " +
                                                      "FROM Equipamentos e, OS os, Clientes c " +
                                                      "WHERE e.OSID = os.ID AND c.ID = os.ClienteId AND Situacao <> 'Concluído' " +
                                                      "AND Situacao <> 'Concluído - A Retirar' AND Situacao <> 'Cancelado' AND Situacao <> 'Sem Conserto' " +
                                                      "AND Situacao <> 'Orçamento Não Aprovado' ORDER BY Situacao ASC ", conexao);
                DataTable tabela = new DataTable();
                SqlDataAdapter dados = new SqlDataAdapter();
                dados.SelectCommand = qrComando;
                conexao.Open();
                dados.Fill(tabela);
                conexao.Close();
                return tabela;
            }
            catch(Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Encher_Tabela_Resumo_Finalizados()
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT os.ID as 'Cod.', os.DataAbertura as 'Data/Hora', c.Nome, " +
                                                      "e.Equipamento, e.ObsIniciais as 'Observações Iniciais', os.Situacao as 'Situação' " +
                                                      "FROM Equipamentos e, OS os, Clientes c " +
                                                      "WHERE e.OSID = os.ID AND c.ID = os.ClienteId AND Situacao IN ('Concluído', 'Cancelado', " +
                                                      "'Sem Conserto', 'Orçamento Não Aprovado') ORDER BY Situacao ASC ", conexao);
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
        //Encher dtResumo ao clicar nos icones
        public DataTable Encher_Tabela_Resumo_Icones(string s)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT os.ID as 'Cod.', os.DataAbertura as 'Data/Hora', c.Nome, " +
                                                      "e.Equipamento, e.ObsIniciais as 'Observações Iniciais', os.Situacao as 'Situação' " +
                                                      "FROM Equipamentos e, OS os, Clientes c " +
                                                      "WHERE e.OSID = os.ID AND c.ID = os.ClienteId AND Situacao = @s", conexao);
                qrComando.Parameters.AddWithValue("@s", s);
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
        public DataTable Encher_Tabela_Resumo_Icone_emExecucao()
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT os.ID as 'Cod.', os.DataAbertura as 'Data/Hora', c.Nome, " +
                                                      "e.Equipamento, e.ObsIniciais as 'Observações Iniciais', os.Situacao as 'Situação' " +
                                                      "FROM Equipamentos e, OS os, Clientes c " +
                                                      "WHERE e.OSID = os.ID AND c.ID = os.ClienteId AND Situacao IN ('Sendo Executado', "+
                                                      "'Aguardando Peças', 'Serviço Parado')", conexao);                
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
        public DataTable Encher_Tabela_OS(int id)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT os.ID as 'OS(num)',os.DataAbertura as 'Abertura',os.Atendente, " +
                                                      "os.UltimaAlteracao as 'Última Alteração', os.Situacao as 'Situação' " +
                                                      "FROM OS os, Clientes c WHERE os.ClienteId = c.ID " +
                                                      "AND c.ID = @id ",conexao);
                qrComando.Parameters.AddWithValue("@id", id);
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
        public DataTable Encher_Tabela_OS_Ocultar(int id)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT os.ID as 'OS(num)',os.DataAbertura as 'Abertura',os.Atendente, " +
                                                      "os.UltimaAlteracao as 'Última Alteração', os.Situacao as 'Situação' " +
                                                      "FROM OS os, Clientes c WHERE os.ClienteId = c.ID AND c.ID = @id " +
                                                      "AND os.Situacao != 'Cancelado'", conexao);
                qrComando.Parameters.AddWithValue("@id", id);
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
        public Modelo_Dados_Orcamento Dados_Orcamento(int id)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT os.ID, os.ClienteId, os.Atendente, os.DataAbertura, os.UltimaAlteracao, os.Situacao, os.Previsao, " +
                                                      "e.Equipamento, e.Marca, e.Modelo, e.SN, e.ChkList, e.ObsIniciais, os.Desconto, os.Tecnico " +
                                                      "FROM Equipamentos e, OS os " + "WHERE e.OSID = os.ID AND os.ID = @id ", conexao);
                qrComando.Parameters.AddWithValue("@id", id);
                conexao.Open();
                Modelo_Dados_Orcamento modelo = new Modelo_Dados_Orcamento();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                    modelo.Id = Convert.ToInt32(dados["ID"]);
                    modelo.ClienteId = Convert.ToInt32(dados["ClienteId"]);
                    modelo.Atendente = Convert.ToString(dados["Atendente"]);
                    modelo.Data = Convert.ToDateTime(dados["DataAbertura"]);                    
                    modelo.Situacao = Convert.ToString(dados["Situacao"]);
                    try
                    {
                        modelo.UltimaAlteracao = Convert.ToDateTime(dados["UltimaAlteracao"]);
                        modelo.Previsao = Convert.ToInt32(dados["Previsao"]);
                        modelo.Desconto = Convert.ToDecimal(dados["Desconto"]);
                    }
                    catch { }
                    modelo.Equipamento = Convert.ToString(dados["Equipamento"]);
                    modelo.Marca = Convert.ToString(dados["Marca"]);
                    modelo.Modelo = Convert.ToString(dados["Modelo"]);
                    modelo.Sn = Convert.ToString(dados["SN"]);
                    modelo.ChkList = Convert.ToString(dados["ChkList"]);
                    modelo.Obs = Convert.ToString(dados["ObsIniciais"]);
                    modelo.Tecnico = Convert.ToString(dados["Tecnico"]);
                }
                conexao.Close();
                return modelo;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Gravar_Observacoes_Orcamento(Modelo_Dados_Orcamento modelo)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("UPDATE OS SET Parecer = @OBS, Situacao = @SIT, AberturaOrcamento =@DATA, UltimaAlteracao =@DATA, " +
                    " Previsao =@PREV, Desconto =@DESC, Tecnico = @TEC WHERE ID = @ID", conexao);
                qrComando.Parameters.AddWithValue("@OBS", modelo.Parecer);
                qrComando.Parameters.AddWithValue("@SIT", modelo.Situacao);
                qrComando.Parameters.AddWithValue("@DATA", DateTime.Now);
                qrComando.Parameters.AddWithValue("@PREV", modelo.Previsao);
                qrComando.Parameters.AddWithValue("@DESC", modelo.Desconto);
                qrComando.Parameters.AddWithValue("@ID", modelo.Id);
                qrComando.Parameters.AddWithValue("@TEC", modelo.Tecnico);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Gravar_itens_Servicos(DataTable tabela, int i)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand();
                string test;               
                int c = new int();
                foreach (DataRow row in tabela.Rows)
                {
                    test = tabela.Rows[c]["Cód. S"].ToString();
                    if (test == "-")
                    {
                        qrComando = new SqlCommand("INSERT INTO ItemOS (OSID, ItemID, Valor) " +
                                                                              "VALUES (@OSID, @Itemid, @Valor)", conexao);
                        qrComando.Parameters.AddWithValue("@OSID", i);
                        qrComando.Parameters.AddWithValue("@Itemid", tabela.Rows[c]["Cód. P"].ToString());
                        qrComando.Parameters.AddWithValue("@Valor", Convert.ToDecimal(tabela.Rows[c]["Valor"].ToString()
                                                          .Replace("R", "").Replace("$", "").Trim()));  //remover o cifrao da string
                        conexao.Open();
                        qrComando.ExecuteNonQuery();
                        conexao.Close();
                    }
                    else
                    {
                        qrComando = new SqlCommand("INSERT INTO ServicoOS (OSID, ServicoID, Valor) " +
                                                      "VALUES (@OSID, @ServicoId, @Valor)", conexao);
                        qrComando.Parameters.AddWithValue("@OSID", i);
                        qrComando.Parameters.AddWithValue("@ServicoId", Convert.ToInt32(tabela.Rows[c]["Cód. S"].ToString()));
                        qrComando.Parameters.AddWithValue("@Valor", Convert.ToDecimal(tabela.Rows[c]["Valor"].ToString()
                                                          .Replace("R", "").Replace("$", "").Trim()));
                        conexao.Open();
                        qrComando.ExecuteNonQuery();
                        conexao.Close();
                    }
                    c = c +1;
                }                   
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Encher_Tabela_Servicos(int id)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT s.ID as 'Cód. S', null as 'Cód. P', s.Servico as 'Serviço/Item', sos.Valor " +
                                                      "FROM Servicos s, ServicoOS sos " +
                                                      "WHERE s.ID = sos.ServicoID AND sos.OSID = @id", conexao);
                qrComando.Parameters.AddWithValue("@id", id);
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
        public DataTable Encher_Tabela_Itens(int id)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                //SqlCommand qrComando = new SqlCommand("SELECT Item as 'Serviço/Item', Valor FROM ItemOS " +
                //                                      "WHERE OSID = @id", conexao);
                SqlCommand qrComando = new SqlCommand("SELECT null as 'Cód. S', i.ID as 'Cód. P', i.Item as 'Serviço/Item', ios.Valor " +
                                                      "FROM Itens i, ItemOS ios " +
                                                      "WHERE i.ID = ios.ItemID AND ios.OSID = @id", conexao);
                qrComando.Parameters.AddWithValue("@id", id);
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
        public string Texto_Orcamento(int id)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT Parecer FROM OS WHERE ID = @id", conexao);
                qrComando.Parameters.AddWithValue("@id", id);
                string texto = "";
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                    texto = dados["Parecer"].ToString();
                }                
                conexao.Close();
                return texto;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Gravar_Data_Retirada(int id)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("UPDATE OS SET DataRetirada = @data WHERE ID = @id",conexao);
                qrComando.Parameters.AddWithValue("@data", DateTime.Now);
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
        public bool Equipamento_Retirado(int id)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT DataRetirada FROM OS WHERE ID = @id AND DataRetirada IS NOT NULL",conexao);
                qrComando.Parameters.AddWithValue("@id", id);
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                string s = "";
                while (dados.Read())
                {
                   s = dados["DataRetirada"].ToString();
                }
                conexao.Close();
                if (s == "" || s == null)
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
        public string Data_Equipamento_foi_Retirado(int id)
        {
            try
            {
                string server = string_server();
                string s = "";
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT DataRetirada FROM OS WHERE ID = @id AND DataRetirada IS NOT NULL", conexao);
                qrComando.Parameters.AddWithValue("@id", id);
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                     s = Convert.ToString(dados["DataRetirada"]);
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