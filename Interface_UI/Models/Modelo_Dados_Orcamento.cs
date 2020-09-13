using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Interface_UI
{
    public class Modelo_Dados_Orcamento
    {
        string atendente, situacao, equipamento, marca, modelo, sn, chklist, obs, tecnico, parecer;
        int id, previsao, clienteid;
        decimal desconto;
        DateTime data, ultimaalteracao;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public int ClienteId
        {
            get { return clienteid; }
            set { clienteid = value; }
        }
        public int Previsao
        {
            get { return previsao; }
            set { previsao = value; }
        }            
        public string Atendente
        {
            get { return atendente; }
            set { atendente = value; }
        }
        public string Situacao
        {
            get { return situacao; }
            set { situacao = value; }
        }
        public string Equipamento
        {
            get { return equipamento; }
            set { equipamento = value; }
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
        public string Sn
        {
            get { return sn; }
            set { sn = value; }
        }
        public string ChkList
        {
            get { return chklist; }
            set { chklist = value; }
        }
        public string Obs
        {
            get { return obs; }
            set { obs = value; }
        }
        public string Tecnico
        {
            get { return tecnico; }
            set { tecnico = value; }
        }
        public string Parecer
        {
            get { return parecer; }
            set { parecer = value; }
        }
        public decimal Desconto
        {
            get { return desconto; }
            set { desconto = value; }
        }
        public DateTime Data
        {
            get { return data; }
            set { data = value; }
        }
        public DateTime UltimaAlteracao
        {
            get { return ultimaalteracao; }
            set { ultimaalteracao = value; }
        }
    }
}
