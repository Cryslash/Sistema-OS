using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;

namespace Updater.Data
{
    class Version_DAL
    {
        string server = @"Data Source=.\SQLEXPRESS;Initial Catalog=CL_DB;User Id=sa;pwd=123";
        SqlConnection conexao = null;

        public void Gravar_Alerta_Versao(string s)
        {
            try
            {
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("UPDATE Sistema SET Alerta_Versao = @versao WHERE ID = 1", conexao);
                qrComando.Parameters.AddWithValue("@versao", s);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
    }
}