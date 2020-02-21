using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Interface_UI
{
    public class Modelo_Equipamento
    {
        string nome, marca, modelo, serial, chklist, obs;
        int id, osid; 
        
        public int ID
        {
            get { return id; }
            set { id = value; }
        }
        public int OSID
        {
            get { return osid; }
            set { osid = value; }
        }
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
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
        public string Serial
        {
            get { return serial; }
            set { serial = value; }
        }
        public string ChkList
        {
            get { return chklist; }
            set { chklist = value; }
        }
        public string OBS
        {
            get {return obs; }
            set {obs = value; }
        }
    }
}
