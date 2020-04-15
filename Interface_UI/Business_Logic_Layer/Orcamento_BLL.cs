using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace Interface_UI
{
    class Orcamento_BLL
    {
        Orcamento_DAL orcamentoDal = null;

        public Modelo_Cliente Dados_do_ClienteDAL(int id)
        {
            Modelo_Cliente modelo = new Modelo_Cliente();
            try
            {                
                orcamentoDal = new Orcamento_DAL();
                modelo = orcamentoDal.Dados_do_Cliente(id);
                return modelo;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Atualizar_OrcamentoDAL(int id, string str)
        {
            try
            {
                orcamentoDal = new Orcamento_DAL();
                orcamentoDal.Atualizar_Orcamento(id, str);
            }
            catch (Exception erro)
            {
                throw erro;
            }            
        }
        public void Finalizar_OrcamentoDAL(int id, string str)
        {
            try
            {
                orcamentoDal = new Orcamento_DAL();
                orcamentoDal.Finalizar_Orcamento(id, str);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Gravar_Aprovacao_OrcamentoDAL(int id)
        {
            try
            {
                orcamentoDal = new Orcamento_DAL();
                orcamentoDal.Gravar_Aprovacao_Orcamento(id);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

    }
}
