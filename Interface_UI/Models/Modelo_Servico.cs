using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Interface_UI
{
    class Modelo_Servico
    {
        int id, categoria;
        string servico;
        decimal valor;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Servico
        {
            get { return servico; }
            set { servico = value; }
        }
        public int Categoria
        {
            get { return categoria; }
            set { categoria = value; }
        }
        public decimal Valor
        {
            get { return valor; }
            set { valor = value; }
        }

    }
}
