using System;
using System.Data;
using System.Data.SqlClient;

namespace LivroCaixa
{
    public class Conexao : IDisposable
    {
        public SqlConnection conn;
        private string strConexao = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\LivroCaixa.mdf;Integrated Security=True;Connect Timeout=30;Language=Portuguese";

        public Conexao(object usuario = null)
        {
            conn = new SqlConnection(strConexao);
        }

        public void open()
        {
            if (conn != null && conn.State != ConnectionState.Open)
            {
                conn.Open();
            }
        }

        public void Dispose()
        {
            if (conn != null && conn.State == ConnectionState.Open)
            {
                conn.Close();
                conn.Dispose();
            }
        }
    }
}
