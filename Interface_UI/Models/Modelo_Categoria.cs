using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Interface_UI
{
    class Modelo_Categoria
    {
        int id;
        string categoria, chklist;        

        public int ID
        {
            get { return id; }
            set { id = value; }
        }
        public string Categoria
        {
            get { return categoria; }
            set { categoria = value; }
        }
        public string ChkList
        {
            get { return chklist; }
            set { chklist = value; }
        }
    }
}
