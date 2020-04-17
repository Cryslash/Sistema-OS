using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Interface_UI
{
    public class Modelo_Dados_Empresa
    {
        string nome, endereco_1, endereco_2, telefone, email, lema, logo, clausulas; 

        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }
        
        public string Endereco_1
        {
            get { return endereco_1; }
            set { endereco_1 = value; }
        }

        public string Endereco_2
        {
            get { return endereco_2; }
            set { endereco_2 = value; }
        }

        public string Telefone
        {
            get { return telefone; }
            set { telefone = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public string Lema
        {
            get { return lema; }
            set { lema = value; }
        }

        public string Logo
        {
            get { return logo; }
            set { logo = value; }
        }
        public string Clausulas
        {
            get { return clausulas; }
            set { clausulas = value; }
        }
    }
}
