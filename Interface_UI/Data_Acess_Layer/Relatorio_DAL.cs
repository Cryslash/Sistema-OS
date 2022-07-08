using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace Interface_UI
{
    class Relatorio_DAL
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

        //Consultas Gráficos
        public DataTable Grafico_Top_five_Servicos() //chtTopServicos
        {
            try
            {
                string server = string_server();
                DataTable tabela = new DataTable();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT TOP 5 s.Servico as 'Serviço', COUNT(sos.ServicoID) as 'QTD.', SUM(sos.Valor) as Valor " +
                                                      "FROM ServicoOS sos, Servicos s, OS os WHERE sos.ServicoID = s.ID AND os.ID = sos.OSID "+
                                                      "AND os.UltimaAlteracao >= DATEADD(m,-6,CURRENT_TIMESTAMP) AND os.Situacao = 'Concluído' "+
                                                      "GROUP BY s.Servico ORDER BY COUNT(2) DESC", conexao);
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
        public DataTable Grafico_Servicos_Lucrativos_Mes() //chtServicosLucrativos
        {
            try
            {
                string server = string_server();
                DataTable tabela = new DataTable();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT TOP 5 s.Servico as 'Serviço', COUNT(sos.ServicoID) as 'QTD.', SUM(sos.Valor) as Valor " +
                                                      "FROM ServicoOS sos, Servicos s, OS os WHERE sos.ServicoID = s.ID AND os.ID = sos.OSID " +
                                                      "AND MONTH(os.UltimaAlteracao) = MONTH(CURRENT_TIMESTAMP) AND YEAR(os.UltimaAlteracao) = YEAR(CURRENT_TIMESTAMP) " +
                                                      "AND os.Situacao = 'Concluído' GROUP BY s.Servico ORDER BY COUNT(2) DESC", conexao);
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
        public DataTable Grafico_Top_five_Servicos_QTD() //chtTopServicosQTD
        {
            try
            {
                string server = string_server();
                DataTable tabela = new DataTable();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT TOP 5 s.Servico as 'Serviço', COUNT(sos.ServicoID) as 'QTD.' " +
                                                      "FROM ServicoOS sos, Servicos s, OS os WHERE sos.ServicoID = s.ID AND os.ID = sos.OSID "+
                                                      "AND os.UltimaAlteracao >= DATEADD(m,-6,CURRENT_TIMESTAMP) AND os.Situacao = 'Concluído' "+
                                                      "GROUP BY s.Servico ORDER BY COUNT(2) DESC", conexao);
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
        public DataTable Grafico_Top_five_ServicosQTD_Mes() //chtServicosMes
        {
            try
            {
                string server = string_server();
                DataTable tabela = new DataTable();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT TOP 5 s.Servico as 'Serviço', COUNT(sos.ServicoID) as 'QTD.' " +
                                                      "FROM ServicoOS sos, Servicos s, OS os WHERE sos.ServicoID = s.ID AND os.ID = sos.OSID " +
                                                      "AND MONTH(os.UltimaAlteracao) = MONTH(CURRENT_TIMESTAMP) AND YEAR(os.UltimaAlteracao) " + 
                                                      "= YEAR(CURRENT_TIMESTAMP) AND os.Situacao = 'Concluído' GROUP BY s.Servico ORDER BY COUNT(2) DESC ", conexao);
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
        public string[] Grafico_Qtd_OS_Ultimos_Seis_Meses() //chtAberturaOS
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                DataTable tabela = new DataTable();
                SqlDataAdapter dados = new SqlDataAdapter();
                string[] s = new string[7];
                SqlCommand qrComando = new SqlCommand("SELECT ID, DataAbertura FROM OS WHERE DataAbertura >= DATEADD(m,-6,CURRENT_TIMESTAMP)", conexao);
                //SqlCommand qrComando = new SqlCommand("SELECT ID, DataAbertura FROM OS", conexao);
                dados.SelectCommand = qrComando;
                conexao.Open();             
                dados.Fill(tabela);
                int n = 0;
                foreach (DataRow row in tabela.Rows)
                {
                    DateTime data = Convert.ToDateTime(tabela.Rows[n]["DataAbertura"]);
                    for (int i = 0; i <= 5; i++)
                    {
                        if (data.Month == DateTime.Now.AddMonths(-i).Month)
                        {
                            s[i] = Convert.ToString(Convert.ToInt32(s[i]) + 1);
                        }
                        else
                        {
                            s[i] = Convert.ToString(Convert.ToInt32(s[i]) + 0);
                        }
                    }
                    n++;
                }
                conexao.Close();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string[] Grafico_Consertos_Ultimos_Seis_Meses() //chtAberturaOS
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                DataTable tabela = new DataTable();
                SqlDataAdapter dados = new SqlDataAdapter();
                string[] s = new string[7];
                //SqlCommand qrComando = new SqlCommand("SELECT ID, DataAbertura FROM OS WHERE Situacao = 'Concluído' ", conexao);        //UltimaAlteracao
                //SqlCommand qrComando = new SqlCommand("SELECT ID, UltimaAlteracao FROM OS WHERE Situacao = 'Concluído' AND CAST(UltimaAlteracao as date) BETWEEN CAST(DATEADD(MONTH,-6,GETDATE()) as date) AND CAST(GETDATE() as date) ", conexao);
                SqlCommand qrComando = new SqlCommand("SELECT ID, UltimaAlteracao FROM OS WHERE Situacao = 'Concluído' AND os.UltimaAlteracao >= DATEADD(m,-6,CURRENT_TIMESTAMP) ", conexao);
                dados.SelectCommand = qrComando;
                conexao.Open();
                dados.Fill(tabela);
                int n = 0;
                foreach (DataRow row in tabela.Rows)
                {
                    DateTime data = Convert.ToDateTime(tabela.Rows[n]["UltimaAlteracao"]);
                    for (int i = 0; i <= 5; i++)
                    {
                        if (data.Month == DateTime.Now.AddMonths(-i).Month)
                        {
                            s[i] = Convert.ToString(Convert.ToInt32(s[i]) + 1);
                        }
                        else
                        {
                            s[i] = Convert.ToString(Convert.ToInt32(s[i]) + 0);
                        }
                    }
                    n++;
                }
                conexao.Close();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string[] Grafico_Balanco_Ultimos_Seis_MesesTotal() //chtReceita
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT os.UltimaAlteracao, sos.Valor FROM ServicoOS sos, Servicos s, OS os "+
                                                      "WHERE sos.ServicoID = s.ID AND os.ID = sos.OSID AND os.Situacao = 'Concluído' "+
                                                      "AND os.UltimaAlteracao >= DATEADD(m,-6,CURRENT_TIMESTAMP) " +
                                                      "UNION ALL SELECT os.UltimaAlteracao, ios.Valor FROM OS os, ItemOS ios WHERE "+
                                                      "os.UltimaAlteracao >= DATEADD(m,-6,CURRENT_TIMESTAMP) AND " +
                                                      "ios.OSID = os.ID AND os.Situacao = 'Concluído' ", conexao);

                //SqlCommand qrComando = new SqlCommand("SELECT os.UltimaAlteracao, os.Desconto, sos.Valor FROM ServicoOS sos, Servicos s, OS os " +
                //                                      "WHERE sos.ServicoID = s.ID AND os.ID = sos.OSID AND os.Situacao = 'Concluído' " +
                //                                      "UNION ALL SELECT os.UltimaAlteracao, os.Desconto, ios.Valor FROM OS os, ItemOS ios WHERE " +
                //                                      "ios.OSID = os.ID AND os.Situacao = 'Concluído' ", conexao);

                SqlDataAdapter dados = new SqlDataAdapter();
                DataTable tabela = new DataTable();
                dados.SelectCommand = qrComando;
                conexao.Open();
                dados.Fill(tabela);
                string[] s = new string[7];
                int n = 0;
                foreach (DataRow row in tabela.Rows)
                {
                    DateTime data = Convert.ToDateTime(tabela.Rows[n]["UltimaAlteracao"]);
                    for (int i = 0; i <= 5; i++)
                    {
                        if (data.Month == DateTime.Now.AddMonths(-i).Month)
                        {
                            //s[i] = Convert.ToString(Convert.ToInt32(s[i]) + Convert.ToInt32(tabela.Rows[n]["Valor"]) - Convert.ToInt32(tabela.Rows[n]["Desconto"]));
                            s[i] = Convert.ToString(Convert.ToDecimal(s[i]) + Convert.ToDecimal(tabela.Rows[n]["Valor"]));// - Convert.ToDecimal(tabela.Rows[n]["Desconto"]));
                        }
                        else
                        {
                            //s[i] = Convert.ToString(Convert.ToInt32(s[i]) + 0);
                            s[i] = Convert.ToString(Convert.ToDecimal(s[i]) + 0);
                        }
                    }
                    n++;
                }
                conexao.Close();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string[] Grafico_Balanco_Ultimos_Seis_MesesServicos() //chtReceita
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                //SqlCommand qrComando = new SqlCommand("SELECT os.UltimaAlteracao, sos.Valor FROM ServicoOS sos, Servicos s, OS os "+
                //                                      "WHERE sos.ServicoID = s.ID AND os.ID = sos.OSID AND os.Situacao = 'Concluído' "+
                //                                      "UNION ALL SELECT os.UltimaAlteracao, ios.Valor FROM OS os, ItemOS ios WHERE "+ 
                //                                      "ios.OSID = os.ID AND os.Situacao = 'Concluído' ",conexao);
                SqlCommand qrComando = new SqlCommand("SELECT os.UltimaAlteracao, sos.Valor FROM ServicoOS sos, Servicos s, OS os " +
                                                      "WHERE sos.ServicoID = s.ID AND os.ID = sos.OSID AND os.Situacao = 'Concluído' "+
                                                      "AND os.UltimaAlteracao >= DATEADD(m,-6,CURRENT_TIMESTAMP)", conexao);
                SqlDataAdapter dados = new SqlDataAdapter();
                DataTable tabela = new DataTable();
                dados.SelectCommand = qrComando;
                conexao.Open();
                dados.Fill(tabela);
                string[] s = new string[7];
                int n = 0;
                foreach (DataRow row in tabela.Rows)
                {
                    DateTime data = Convert.ToDateTime(tabela.Rows[n]["UltimaAlteracao"]);
                    for (int i = 0; i <= 5; i++)
                    {
                        if (data.Month == DateTime.Now.AddMonths(-i).Month)
                        {
                            //  s[i] = Convert.ToString(Convert.ToInt32(s[i]) + Convert.ToInt32(tabela.Rows[n]["Valor"]));
                            s[i] = Convert.ToString(Convert.ToDecimal(s[i]) + Convert.ToDecimal(tabela.Rows[n]["Valor"]));
                        }
                        else
                        {
                            // s[i] = Convert.ToString(Convert.ToInt32(s[i]) + 0);
                            s[i] = Convert.ToString(Convert.ToDecimal(s[i]) + 0);
                        }
                    }
                    n++;
                }
                conexao.Close();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            } 
        }
        public string[] Grafico_Balanco_Ultimos_Seis_MesesItens() //chtReceita
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT os.UltimaAlteracao, ios.Valor FROM OS os, ItemOS ios WHERE "+ 
                                                      "ios.OSID = os.ID AND os.Situacao = 'Concluído' "+
                                                      "AND os.UltimaAlteracao >= DATEADD(m,-6,CURRENT_TIMESTAMP) ", conexao);
                SqlDataAdapter dados = new SqlDataAdapter();
                DataTable tabela = new DataTable();
                dados.SelectCommand = qrComando;
                conexao.Open();
                dados.Fill(tabela);
                string[] s = new string[7];
                int n = 0;
                foreach (DataRow row in tabela.Rows)
                {
                    DateTime data = Convert.ToDateTime(tabela.Rows[n]["UltimaAlteracao"]);
                    for (int i = 0; i <= 5; i++)
                    {
                        if (data.Month == DateTime.Now.AddMonths(-i).Month)
                        {
                            //s[i] = Convert.ToString(Convert.ToInt32(s[i]) + Convert.ToInt32(tabela.Rows[n]["Valor"]));
                            s[i] = Convert.ToString(Convert.ToDecimal(s[i]) + Convert.ToDecimal(tabela.Rows[n]["Valor"]));
                        }
                        else
                        {
                            // s[i] = Convert.ToString(Convert.ToInt32(s[i]) + 0);
                            s[i] = Convert.ToString(Convert.ToDecimal(s[i]) + 0);
                        }
                    }
                    n++;
                }
                if (tabela.Rows.Count == 0)
                {
                    for (int i = 0; i <= 5; i++)
                        s[i] = Convert.ToString(Convert.ToDecimal(0));
                }
                conexao.Close();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string[] Grafico_Balanco_Ultimos_Seis_MesesDescontos() //chtReceita
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT UltimaAlteracao, Desconto FROM OS WHERE Situacao = 'Concluído' "+
                    "AND UltimaAlteracao >= DATEADD(m,-6,CURRENT_TIMESTAMP) ", conexao);
                SqlDataAdapter dados = new SqlDataAdapter();
                DataTable tabela = new DataTable();
                dados.SelectCommand = qrComando;
                conexao.Open();
                dados.Fill(tabela);
                string[] s = new string[7];
                int n = 0;
                foreach (DataRow row in tabela.Rows)
                {
                    DateTime data = Convert.ToDateTime(tabela.Rows[n]["UltimaAlteracao"]);
                    for (int i = 0; i <= 5; i++)
                    {
                        if (data.Month == DateTime.Now.AddMonths(-i).Month)
                        {
                            //  s[i] = Convert.ToString(Convert.ToInt32(s[i]) + Convert.ToInt32(tabela.Rows[n]["Desconto"]));
                            s[i] = Convert.ToString(Convert.ToDecimal(s[i]) + Convert.ToDecimal(tabela.Rows[n]["Desconto"]));
                            //s[i] = (Convert.ToDecimal(s[i]) + Convert.ToDecimal(tabela.Rows[n]["Desconto"])).ToString("0.00");
                        }
                        else
                        {
                            // s[i] = Convert.ToString(Convert.ToInt32(s[i]) + 0);
                            s[i] = Convert.ToString(Convert.ToDecimal(s[i]) + 0);
                        }
                    }
                    n++;
                }
                conexao.Close();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }


        //Consultas Painel
        public string Painel_Relatorios(string s)
        {
            try
            {
                string server = string_server();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT COUNT(os.ID) as 'qtd' FROM OS os WHERE os.Situacao = @situacao AND "+
                                                      "MONTH(os.UltimaAlteracao) = MONTH(CURRENT_TIMESTAMP) AND YEAR(os.UltimaAlteracao) = YEAR(CURRENT_TIMESTAMP) ", conexao);
                qrComando.Parameters.AddWithValue("@situacao", s);
                string stg = null;
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                    stg = Convert.ToString(dados["qtd"]);
                }
                conexao.Close();
                return stg;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string Painel_Total_Entradas()
        {
            try
            {
                string server = string_server();
                string s = "0";
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT COUNT(os.ID) as 'qtd' FROM OS os WHERE MONTH(os.DataAbertura) = "+
                                                      "MONTH(CURRENT_TIMESTAMP) AND YEAR(os.DataAbertura) = YEAR(CURRENT_TIMESTAMP)", conexao);
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();                
                while (dados.Read())
                {
                    s = Convert.ToString(dados["qtd"]);
                }
                conexao.Close();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string Painel_ReceitaServicos()
        {
            try
            {
                string server = string_server();
                decimal i = new decimal();
                DataTable tabela = new DataTable();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT os.UltimaAlteracao, sos.Valor FROM ServicoOS sos, Servicos s, OS os "+
                                                      "WHERE sos.ServicoID = s.ID AND os.ID = sos.OSID AND os.Situacao = 'Concluído' "+
                                                      "AND MONTH(os.UltimaAlteracao) = MONTH(CURRENT_TIMESTAMP) AND YEAR(os.UltimaAlteracao)" +
                                                      " = YEAR(CURRENT_TIMESTAMP) ", conexao);
                SqlDataAdapter dados = new SqlDataAdapter();
                dados.SelectCommand = qrComando;
                conexao.Open();
                dados.Fill(tabela);                
                foreach(DataRow row in tabela.Rows)
                {
                    i = i + Convert.ToDecimal(row[1]);
                }
                conexao.Close();
                return Convert.ToString(i);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string Painel_ReceitaPecas()
        {
            try
            {
                string server = string_server();
                decimal i = new decimal();
                DataTable tabela = new DataTable();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT os.UltimaAlteracao, ios.Valor FROM OS os, ItemOS ios WHERE ios.OSID = os.ID AND os.Situacao = 'Concluído' " +
                                                      "AND MONTH(os.UltimaAlteracao) = MONTH(CURRENT_TIMESTAMP) AND YEAR(os.UltimaAlteracao) = YEAR(CURRENT_TIMESTAMP)", conexao);
                SqlDataAdapter dados = new SqlDataAdapter();
                dados.SelectCommand = qrComando;
                conexao.Open();
                dados.Fill(tabela);
                foreach (DataRow row in tabela.Rows)
                {
                    i = i + Convert.ToDecimal(row[1]);
                }
                conexao.Close();
                return Convert.ToString(i);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string Painel_Descontos()
        {
            try
            {
                string server = string_server();
                decimal i = new decimal();
                DataTable tabela = new DataTable();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT UltimaAlteracao, Desconto FROM OS WHERE Situacao = 'Concluído' AND MONTH(UltimaAlteracao) = " +
                                                      "MONTH(CURRENT_TIMESTAMP) AND YEAR(UltimaAlteracao) = YEAR(CURRENT_TIMESTAMP)", conexao);
                SqlDataAdapter dados = new SqlDataAdapter();
                dados.SelectCommand = qrComando;
                conexao.Open();
                dados.Fill(tabela);
                foreach (DataRow row in tabela.Rows)
                {
                    i = i + Convert.ToDecimal(row[1]);
                }
                conexao.Close();
                return Convert.ToString(i);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
    }
}
