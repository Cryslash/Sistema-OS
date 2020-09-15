using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace Interface_UI
{
    class Relatorio_BLL
    {
        Relatorio_DAL relatorio = null;

        public DataTable Grafico_Top_Five_ServicosDAL()
        {
            try
            {
                DataTable tabela = new DataTable();
                relatorio = new Relatorio_DAL();
                tabela = relatorio.Grafico_Top_five_Servicos();
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Grafico_Servicos_Lucrativos_MesDAL()
        {
            try
            {
                DataTable tabela = new DataTable();
                relatorio = new Relatorio_DAL();
                tabela = relatorio.Grafico_Servicos_Lucrativos_Mes();
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Grafico_Top_Five_Servicos_QTDDAL()
        {
            try
            {
                DataTable tabela = new DataTable();
                relatorio = new Relatorio_DAL();
                tabela = relatorio.Grafico_Top_five_Servicos_QTD();
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Grafico_Top_five_ServicosQTD_MesDAL()
        {
            try
            {
                DataTable tabela = new DataTable();
                relatorio = new Relatorio_DAL();
                tabela = relatorio.Grafico_Top_five_ServicosQTD_Mes();
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string[] Grafico_Qtd_OS_Ultimos_Seis_MesesDAL()
        {
            try
            {                
                relatorio = new Relatorio_DAL();
                string[] s = relatorio.Grafico_Qtd_OS_Ultimos_Seis_Meses();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string[] Grafico_Balanco_Ultimos_Seis_MesesTotalDAL()
        {
            try
            {
                relatorio = new Relatorio_DAL();
                string[] s = relatorio.Grafico_Balanco_Ultimos_Seis_MesesTotal();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string[] Grafico_Balanco_Ultimos_Seis_MesesServicosDAL()
        {
            try
            {
                relatorio = new Relatorio_DAL();
                string[] s = relatorio.Grafico_Balanco_Ultimos_Seis_MesesServicos();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string[] Grafico_Balanco_Ultimos_Seis_MesesItensDAL()
        {
            try
            {
                relatorio = new Relatorio_DAL();
                string[] s = relatorio.Grafico_Balanco_Ultimos_Seis_MesesItens();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string[] Grafico_Balanco_Ultimos_Seis_MesesDescontosDAL()
        {
            try
            {
                relatorio = new Relatorio_DAL();
                string[] s = relatorio.Grafico_Balanco_Ultimos_Seis_MesesDescontos();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string[] Grafico_Consertos_Ultimos_Seis_MesesDAL()
        {
            try
            {
                relatorio = new Relatorio_DAL();
                string[] s = relatorio.Grafico_Consertos_Ultimos_Seis_Meses();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string Painel_RelatoriosDAL(string s)
        {
            try
            {
                relatorio = new Relatorio_DAL();
                string stg = relatorio.Painel_Relatorios(s);
                return stg;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string Painel_Total_EntradasDAL()
        {
            try
            {
                relatorio = new Relatorio_DAL();
                string s = relatorio.Painel_Total_Entradas();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string Painel_ReceitaServicosDAL()
        {
            try
            {
                relatorio = new Relatorio_DAL();
                string s = relatorio.Painel_ReceitaServicos();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string Painel_ReceitaPecasDAL()
        {
            try
            {
                relatorio = new Relatorio_DAL();
                string s = relatorio.Painel_ReceitaPecas();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string Painel_DescontosDAL()
        {
            try
            {
                relatorio = new Relatorio_DAL();
                string s = relatorio.Painel_Descontos();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
    }
}
