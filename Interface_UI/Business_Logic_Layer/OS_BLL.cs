using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace Interface_UI
{
    class OS_BLL
    {
        OS_DAL osDAL = null;
        Clientes_DAL clienteDAL = null;


        public int Buscar_Num_OSDAL()
        {
            try
            {
                int ID = new int();
                osDAL = new OS_DAL();
                ID = osDAL.Buscar_Num_OS();
                return ID;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Listar_ClientesDAL()
        {
            try
            {
                Clientes_DAL clienteDAL = new Clientes_DAL();
                DataTable dtCliente = clienteDAL.Listar_Clientes();
                return dtCliente;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Pesquisar_ClientesDAL(string s)
        {
            try
            {
                Clientes_DAL clienteDAL = new Clientes_DAL();
                DataTable dtCliente = clienteDAL.Pesquisar_Cliente(s);
                return dtCliente;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Mostrar_NomeCliente_PorIDDAL(int id)
        {
            try
            {
                clienteDAL = new Clientes_DAL();
                DataTable dtcliente = clienteDAL.Mostrar_NomeCliente_PorID(id);
                return dtcliente;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable ServicosDAL(int Cat)
        {
            try
            {
                osDAL = new OS_DAL();
                DataTable tabela = new DataTable();
                tabela = osDAL.Servicos(Cat);
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable ItensDAL(int Cat)
        {
            try
            {
                osDAL = new OS_DAL();
                DataTable tabela = new DataTable();
                tabela = osDAL.Itens(Cat);
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable CategoriasDAL()
        {
            try
            {
                osDAL = new OS_DAL();
                DataTable tabela = new DataTable();
                tabela = osDAL.Categorias();
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string Categoria_Por_NomeDAL(string nome)
        {
            try
            {
                osDAL = new OS_DAL();
                string s = osDAL.Categoria_Por_Nome(nome);
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Buscar_Servico_Por_IDDAL(int id)
        {
            try
            {
                osDAL = new OS_DAL();
                DataTable tabela = new DataTable();
                tabela = osDAL.Buscar_Servico_Por_ID(id);
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Buscar_Item_Por_IDDAL(int id)
        {
            try
            {
                osDAL = new OS_DAL();
                DataTable tabela = new DataTable();
                tabela = osDAL.Buscar_Item_Por_ID(id);
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Gravar_OSDAL(Modelo_OS OS)
        {
            try
            {
                osDAL = new OS_DAL();
                osDAL.Gravar_OS(OS);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Gravar_EquipamentoDAL(Modelo_Equipamento equipamento)
        {
            try
            {
                osDAL = new OS_DAL();
                osDAL.Gravar_Equipamento(equipamento);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public Modelo_Dados_Orcamento Dados_OrcamentoDAL(int id)
        {
            try
            {
                Modelo_Dados_Orcamento modelo = new Modelo_Dados_Orcamento();
                osDAL = new OS_DAL();
                modelo = osDAL.Dados_Orcamento(id);
                return modelo;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Gravar_Observacoes_OrcamentoDAL(Modelo_Dados_Orcamento modelo)
        {
            try
            {
                osDAL = new OS_DAL();
                osDAL.Gravar_Observacoes_Orcamento(modelo);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Gravar_Itens_ServicosDAL(DataTable tabela, int i)
        {
            try
            {
                osDAL = new OS_DAL();
                osDAL.Gravar_itens_Servicos(tabela, i);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Encher_Tabela_ServicosDAL(int id)
        {
            try
            {
                osDAL = new OS_DAL();
                DataTable tabela = new DataTable();
                tabela = osDAL.Encher_Tabela_Servicos(id);
                OS_DAL osd = new OS_DAL();
                tabela.Merge(osd.Encher_Tabela_Itens(id));
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string Texto_OrcamentoDAL(int id)
        {
            try
            {
                osDAL = new OS_DAL();
                string texto = osDAL.Texto_Orcamento(id);
                return texto;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Gravar_Data_RetiradaDAL(int id)
        {
            try
            {
                osDAL = new OS_DAL();
                osDAL.Gravar_Data_Retirada(id);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public bool Equipamento_RetiradoDAL(int id)
        {
            try
            {
                osDAL = new OS_DAL();
                if (osDAL.Equipamento_Retirado(id) == true)
                {
                    return true;
                }
                else
                {
                    return false;
                }                
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string Data_Equipamento_foi_RetiradoDAL(int id)
        {
            try
            {
                osDAL = new OS_DAL();
                string s = osDAL.Data_Equipamento_foi_Retirado(id);
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
    }
}
