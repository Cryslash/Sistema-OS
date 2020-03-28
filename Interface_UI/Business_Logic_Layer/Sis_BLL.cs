using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace Interface_UI
{
    class Sis_BLL
    {
        Sis_DAL sis = null;

        public string Checar_VersaoDAL()
        {
            try
            {
                sis = new Sis_DAL();
                string s = sis.Checar_Versao();
                if (s == null)
                {
                    s = "1.0.0.0";
                }
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public void Gravar_VersaoDAL(string s)
        {
            try
            {
                sis = new Sis_DAL();
                sis.Gravar_Versao(s);
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        
        public string Verificar_Alerta_VersaoDAL()
        {
            try
            {
                sis = new Sis_DAL();
                string s = sis.Verificar_Alerta_Versao();
                return s;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
    }
}
