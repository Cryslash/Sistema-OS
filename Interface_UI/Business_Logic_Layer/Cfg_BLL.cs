using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace Interface_UI
{
    class Cfg_BLL
    {
        Cfg_DAL cfg = null;

        //Usuários
        public void Gravar_UsuarioDAL(Modelo_Login modelo)
        {
            try
            {
                cfg = new Cfg_DAL();
                cfg.Gravar_Usuario(modelo);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public bool Usuario_IndisponivelDAL(string s)
        {
            cfg = new Cfg_DAL();
            if (cfg.Usuario_Indisponivel(s) == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public void Atualizar_Senha_UsuarioDAL(Modelo_Login modelo)
        {
            try
            {
                cfg = new Cfg_DAL();
                cfg.Atualizar_Senha_Usuario(modelo);
            }
            catch (Exception erro)
            {
                throw erro;
            }            
        }
        public void Atualizar_Nivel_UsuarioDAL(Modelo_Login modelo)
        {
            try
            {
                cfg = new Cfg_DAL();
                cfg.Atualizar_Nivel_Usuario(modelo);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Encher_UsuarioDAL()
        {
            try
            {
                DataTable tabela = new DataTable();
                Cfg_DAL cfg = new Cfg_DAL();
                tabela = cfg.Encher_Usuario();
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Apagar_UsuarioDAL(string s)
        {
            try
            {
                Cfg_DAL cfg = new Cfg_DAL();
                cfg.Apagar_Usuario(s);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        //Serviços
        public DataTable Encher_Tabela_ServicosDAL()
        {
            try
            {
                cfg = new Cfg_DAL();
                DataTable tabela = cfg.Encher_Tabela_Servicos();
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public String[] Encher_cbCategoriaDAL()
        {
            try
            {
                cfg = new Cfg_DAL();
                string[] servicos = cfg.Encher_cbCategoria();
                return servicos;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public int Buscar_Servico_IDDAL()
        {
            try
            {
                cfg = new Cfg_DAL();
                int i = cfg.Buscar_Servico_ID();
                return i;                
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Gravar_ServicoDAL(Modelo_Servico servico)
        {
            try
            {
                cfg = new Cfg_DAL();               
                cfg.Gravar_Servico(servico);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Atualizar_ServicoDAL(Modelo_Servico servico)
        {
            try
            {
                cfg = new Cfg_DAL();
                cfg.Atualizar_Servico(servico);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Apagar_ServicoDAL(int i)
        {
            try
            {
                cfg = new Cfg_DAL();
                cfg.Apagar_Servico(i);
            }
            catch(Exception erro)
            {
                throw erro;
            }
        }
        //Itens
        public DataTable Encher_Tabela_ItensDAL()
        {
            try
            {
                cfg = new Cfg_DAL();
                DataTable tabela = cfg.Encher_Tabela_Itens();
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public String[] Encher_cbCategoriaItemDAL()
        {
            try
            {
                cfg = new Cfg_DAL();
                string[] servicos = cfg.Encher_cbCategoriaItem();
                return servicos;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public int Buscar_Item_IDDAL()
        {
            try
            {
                cfg = new Cfg_DAL();
                int i = cfg.Buscar_Item_ID();
                return i;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Gravar_ItemDAL(Modelo_Item item)
        {
            try
            {
                cfg = new Cfg_DAL();
                cfg.Gravar_Item(item);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Atualizar_ItemDAL(Modelo_Item item)
        {
            try
            {
                cfg = new Cfg_DAL();
                cfg.Atualizar_Item(item);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Apagar_ItemDAL(int i)
        {
            try
            {
                cfg = new Cfg_DAL();
                cfg.Apagar_Item(i);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        //Categoria
        public int Buscar_Categoria_IDDAL()
        {
            try
            {
                cfg = new Cfg_DAL();
                int i = cfg.Buscar_Categoria_ID();
                return i;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public DataTable Encher_Tabela_CategoriaDAL()
        {
            try
            {
                cfg = new Cfg_DAL();
                DataTable tabela = cfg.Encher_Tabela_Categoria();
                return tabela;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Gravar_CategoriaDAL(Modelo_Categoria modelo)
        {
            try
            {
                cfg = new Cfg_DAL();
                cfg.Gravar_Categoria(modelo);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Atualizar_CategoriaDAL(Modelo_Categoria modelo)
        {
            try
            {
                cfg = new Cfg_DAL();
                cfg.Atualizar_Categoria(modelo);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Apagar_CategoriaDAL(int i)
        {
            try
            {
                cfg = new Cfg_DAL();
                cfg.Apagar_Categoria(i);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public int Buscar_CategoriaDAL(string cat)
        {
            try
            {
                cfg = new Cfg_DAL();
                int id;
                if (cat == "Todas")
                {                    
                    id = 0;                    
                }
                else
                {
                    id = cfg.Buscar_Categoria(cat);                    
                }
                return id;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        // Email
        public string[] Buscar_Conta_EmailDAL()
        {
            try
            {
                Cfg_DAL cfg = new Cfg_DAL();
                string[] s = new string[4];
                s = cfg.Buscar_Conta_Email() ;
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Gravar_Conta_EmailDAL(string[] args)
        {
            try
            {
                cfg = new Cfg_DAL();
                cfg.Gravar_Conta_Email(args);                
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        //Dados Empresa
        public void Atualizar_DadosDAL(Modelo_Dados_Empresa modelo)
        {
            try
            {
                cfg = new Cfg_DAL();
                cfg.Atualizar_Dados(modelo);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public Modelo_Dados_Empresa Buscar_DadosDAL()
        {
            try
            {
                Modelo_Dados_Empresa modelo = new Modelo_Dados_Empresa();
                Cfg_DAL cfg = new Cfg_DAL();
                modelo = cfg.Buscar_Dados();
                return modelo;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        // Registro
        public void Gravar_RegistroDAL(string key, string days)
        {
            try
            {
                Cfg_DAL cfg = new Cfg_DAL();
                DateTime date = DateTime.Now;
                cfg.Gravar_Registro(key, days, date);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public string Ler_RegistroDAL()
        {
            try
            {
                Cfg_DAL cfg = new Cfg_DAL();
                string key = cfg.Ler_Registro();
                return key;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string Ler_PeriodoDAL()
        {
            try
            {
                Cfg_DAL cfg = new Cfg_DAL();
                string data = cfg.Ler_Periodo();
                return data;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }   
        public DateTime Ler_Data_AtivacaoDAL()
        {
            try
            {                
                Cfg_DAL cfg = new Cfg_DAL();
                DateTime data = cfg.Ler_Data_Ativacao();
                return data;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public string Ler_HardwareIDDAL()
        {
            try
            {
                Cfg_DAL cfg = new Cfg_DAL();
                string HID = cfg.Ler_HardwareID();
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
                Cfg_DAL cfg = new Cfg_DAL();
                cfg.Gravar_HardwareID(HID);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }


    }
}
