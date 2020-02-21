using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Interface_UI
{
    class Modelo_OS
    {
        string atendente, situacao;
        int id, clienteid;
        DateTime data;

        public int ID
        {
            get { return id; }
            set {id = value; }
        }
        public int ClienteID
        {
            get { return clienteid; }
            set { clienteid = value; }
        }
        public string Atendente
        {
            get { return atendente; }
            set {atendente = value; }
        }
        public DateTime Data
        {
            get {return data; }
            set { data = value; }
        }
        public string Situacao
        {
            get { return situacao; }
            set { situacao = value; }
        }
    }
}
