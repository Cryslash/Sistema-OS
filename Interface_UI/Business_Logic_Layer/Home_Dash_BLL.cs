using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace Interface_UI
{
    class Home_Dash_BLL
    {
        OS_DAL osDAL = null;

        public int Resumo_AbertoDAL()
        {
            try
            {
                int i;
                osDAL = new OS_DAL();
                i = osDAL.Resumo_Aberto();
                return i;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public int Resumo_Aguardando_AprovacaoDAL()
        {
            try
            {
                int i;
                osDAL = new OS_DAL();
                i = osDAL.Resumo_Aguardando_Aprovacao();
                return i;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public int Resumo_Orcamento_AprovadoDAL()
        {
            try
            {
                int i;
                osDAL = new OS_DAL();
                i = osDAL.Resumo_Orcamento_Aprovado();
                return i;
            }
            catch(Exception erro)
            {
                throw erro;
            }
        }
        public int Resumo_Em_ConsertoDAL()
        {
            try
            {
                int i;
                osDAL = new OS_DAL();
                i = osDAL.Resumo_Em_Conserto();
                return i;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public int Resumo_A_RetirarDAL()
        {
            try
            {
                int i;
                osDAL = new OS_DAL();
                i = osDAL.Resumo_A_Retirar();
                return i;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Encher_Tabela_Resumo_DAL()
        {
            try
            {
                osDAL = new OS_DAL();
                DataTable tabela = new DataTable();
                tabela = osDAL.Encher_Tabela_Resumo();
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Encher_Tabela_Resumo_FinalizadosDAL()
        {
            try
            {
                osDAL = new OS_DAL();
                DataTable tabela = new DataTable();
                tabela = osDAL.Encher_Tabela_Resumo_Finalizados();
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Encher_Tabela_Resumo_IconesDAL(string s)
        {
            try
            {
                osDAL = new OS_DAL();
                DataTable tabela = new DataTable();
                tabela = osDAL.Encher_Tabela_Resumo_Icones(s);
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Encher_Tabela_Resumo_Icone_emExecucaoDAL()
        {
            try
            {
                osDAL = new OS_DAL();
                DataTable tabela = new DataTable();
                tabela = osDAL.Encher_Tabela_Resumo_Icone_emExecucao();
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Encher_Tabela_OS_DAL(int id)
        {
            try
            {
                osDAL = new OS_DAL();
                DataTable tabela = new DataTable();
                tabela = osDAL.Encher_Tabela_OS(id);
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Encher_Tabela_OS_Ocultar_DAL(int id)
        {
            try
            {
                osDAL = new OS_DAL();
                DataTable tabela = new DataTable();
                tabela = osDAL.Encher_Tabela_OS_Ocultar(id);
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Pesquisar_OSDAL(int i)
        {
            try
            {
                DataTable tabela = new DataTable();
                osDAL = new OS_DAL();
                tabela = osDAL.Pesquisar_OS(i);
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
    }
}