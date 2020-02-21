using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Interface_UI
{
    public class Modelo_Login
        {
            string nome, senha, nivel;

            public string Nome
            {
                get { return nome; }
                set { nome = value; }
            }
            public string Senha
            {
                get { return senha; }
                set { senha = value; }
            }
            public string Nivel
            {
                get { return nivel; }
                set { nivel = value; }
            }
    }    
}
