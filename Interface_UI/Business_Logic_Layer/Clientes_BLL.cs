using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace Interface_UI
{
    class Clientes_BLL
    {
        Clientes_DAL clienteDAL = null;

        public void Gravar_ClienteDAL(Modelo_Cliente cliente)
        {
            try
            {
                clienteDAL = new Clientes_DAL();
                clienteDAL.Gravar_Cliente(cliente);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Listar_ClientesDAL()
        {
            DataTable tabela = new DataTable();
            try
            {                
                clienteDAL = new Clientes_DAL();
                tabela = clienteDAL.Listar_Clientes();
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Pesquisar_ClienteDAL(string nome)
        {
            DataTable tabela = new DataTable();
            try
            {
                clienteDAL = new Clientes_DAL();
                tabela = clienteDAL.Pesquisar_Cliente(nome);
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Pesquisar_Cliente_CPFDAL(string cpf)
        {
            DataTable tabela = new DataTable();
            try
            {
                clienteDAL = new Clientes_DAL();
                tabela = clienteDAL.Pesquisar_Cliente_CPF(cpf);
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Excluir_ClienteDAL(int id)
        {
            try
            {
                clienteDAL = new Clientes_DAL();
                clienteDAL.Excluir_cliente(id);
            }
            catch(Exception erro)
            {
                throw erro;
            }
        }
        public void Editar_ClienteDAL(Modelo_Cliente cliente)
        {
            try
            {
                Clientes_DAL clienteDAL = new Clientes_DAL();
                clienteDAL.Editar_Cliente(cliente);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
    }
}
