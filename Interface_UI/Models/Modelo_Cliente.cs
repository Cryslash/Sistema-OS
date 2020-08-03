using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Interface_UI
{
    public class Modelo_Cliente
    {
        string nome, cpf, endereco, bairro, cidade, estado, cep, fone, cel, email;
        DateTime data;
        int id;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public DateTime Data
        {
            get { return data; }
            set { data = value; }
        }
        public string Nome
        {
            get { return nome; }
            set { nome = value; }            
        }
        public string Cpf
        {
            get {return cpf;}
            set {cpf = value;}            
        }
        public string Endereco
        {
            get {return endereco ;}
            set {endereco = value ;}            
        }
        public string Bairro
        {
            get { return bairro; }
            set { bairro = value; }
        }
        public string Cidade
        {
            get {return cidade ;}
            set {cidade = value ;}            
        }
        public string Estado 
        {
            get {return estado ;}
            set {estado = value ;}            
        }
        public string Cep
        {
            get {return cep ;}
            set {cep = value ;}            
        }
        public string Fone
        {
            get {return fone  ;}
            set {fone = value ;}            
        }
        public string Cel
        {
            get {return cel ;}
            set {cel = value ;}            
        }
        public string Email
        {
            get {return email ;}
            set {email = value ;}            
        }
    }
}
