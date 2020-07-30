using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_UI
{
    class Modelo_Item
    {
        int id, categoria;
        string servico, marca, modelo;
        decimal valor;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Item
        {
            get { return servico; }
            set { servico = value; }
        }
        public string Marca
        {
            get { return marca; }
            set { marca = value; }
        }
        public string Modelo
        {
            get { return modelo; }
            set { modelo = value; }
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
