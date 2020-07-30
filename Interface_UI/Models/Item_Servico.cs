using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Interface_UI
{
    public class Item_Servico
    {
        private int id;
        public int Id
        {
            get {return id;}
            set {id = value;}
        }

        private int id2;
        public int Id2
        {
            get { return id2; }
            set { id2 = value; }
        }

        private string servico;
        public string Servico
        {
            get {return servico;}
            set {servico = value;}
        }

        private decimal valor;
        public decimal Valor
        {
            get {return valor;}
            set {valor = value;}
        }

        public Item_Servico(int empid, int empid2, string empservico, decimal empvalor)
        {
            this.id = empid;
            this.id2 = empid2;
            this.servico = empservico;
            this.valor = empvalor; 
        }
    }

   

}
