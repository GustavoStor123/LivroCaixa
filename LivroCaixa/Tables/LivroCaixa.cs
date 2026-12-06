using System;
using System.Data.SqlClient;

namespace LivroCaixa.Tables
{
    public class LivroCaixa
    {
        public int IdLivroCaixa { get; set; }
        public decimal valorTransportado { get; set; }
        public int mes { get; set; }
        public int ano { get; set; }
        public bool stLivroFechado { get; set; }

        public void abrirOuBuscarMesAtual(Conexao con)
        {
            int mesAtual = DateTime.Now.Month;
            int anoAtual = DateTime.Now.Year;

            string sql = "SELECT * FROM LivroCaixa WHERE mes = @mes AND ano = @ano";
            SqlCommand cmd = new SqlCommand(sql, con.conn);
            cmd.Parameters.AddWithValue("@mes", mesAtual);
            cmd.Parameters.AddWithValue("@ano", anoAtual);

            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                if (dr.Read())
                {
                    IdLivroCaixa = Convert.ToInt32(dr["IdLivroCaixa"]);
                    valorTransportado = Convert.ToDecimal(dr["valorTransportado"]);
                    mes = mesAtual;
                    ano = anoAtual;
                    stLivroFechado = Convert.ToBoolean(dr["stLivroFechado"]);
                    return;
                }
            }

            string insertSql = "INSERT INTO LivroCaixa (valorTransportado, mes, ano, stLivroFechado) OUTPUT INSERTED.IdLivroCaixa VALUES (0, @mes, @ano, 0)";
            SqlCommand insertCmd = new SqlCommand(insertSql, con.conn);
            insertCmd.Parameters.AddWithValue("@mes", mesAtual);
            insertCmd.Parameters.AddWithValue("@ano", anoAtual);

            IdLivroCaixa = Convert.ToInt32(insertCmd.ExecuteScalar());
            mes = mesAtual;
            ano = anoAtual;
            valorTransportado = 0;
            stLivroFechado = false;
        }
    }
}
