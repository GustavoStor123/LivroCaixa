using System;
using System.Data;
using System.Data.SqlClient;

namespace LivroCaixa.Tables
{
    public class Lancamento
    {
        public int IdLancamento { get; set; }
        public string descricao { get; set; }
        public int idLivroCaixa { get; set; }
        public decimal valor { get; set; }
        public char tipoLancamento { get; set; }
        public DateTime data { get; set; }
        public int idUsuarioResponsavel { get; set; }

        public void inserir(Conexao con)
        {
            string sql = @"INSERT INTO Lancamento (descricao, idLivroCaixa, valor, tipoLancamento, data, idUsuarioResponsavel)
                           VALUES (@descricao, @idLivroCaixa, @valor, @tipo, @data, @idUsuario)";
            SqlCommand cmd = new SqlCommand(sql, con.conn);
            cmd.Parameters.AddWithValue("@descricao", descricao);
            cmd.Parameters.AddWithValue("@idLivroCaixa", idLivroCaixa);
            cmd.Parameters.AddWithValue("@valor", valor);
            cmd.Parameters.AddWithValue("@tipo", tipoLancamento);
            cmd.Parameters.AddWithValue("@data", data);
            cmd.Parameters.AddWithValue("@idUsuario", idUsuarioResponsavel);
            cmd.ExecuteNonQuery();
        }

        public static DataTable listarPorLivro(Conexao con, int idLivro)
        {
            string sql = @"SELECT IdLancamento, descricao AS [Descrição], valor AS [Valor], 
                           CASE WHEN tipoLancamento = 'C' THEN 'Entrada (Crédito)' ELSE 'Saída (Débito)' END AS [Tipo],
                           CONVERT(VARCHAR(10), data, 103) AS [Data]
                           FROM Lancamento WHERE idLivroCaixa = @idLivro ORDER BY data DESC";
            SqlDataAdapter da = new SqlDataAdapter(sql, con.conn);
            da.SelectCommand.Parameters.AddWithValue("@idLivro", idLivro);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}
