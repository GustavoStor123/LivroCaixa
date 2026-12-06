using System;
using System.Data.SqlClient;

namespace LivroCaixa.Tables
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string nome { get; set; }
        public string login { get; set; }
        public string senha { get; set; }
        public string perfil { get; set; }
        public string cpf { get; set; }

        public bool autenticar(Conexao con)
        {
            string sql = "SELECT * FROM Usuario WHERE login = @login AND senha = @senha";
            SqlCommand cmd = new SqlCommand(sql, con.conn);
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@senha", senha);

            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                if (dr.Read())
                {
                    IdUsuario = Convert.ToInt32(dr["IdUsuario"]);
                    nome = dr["nome"].ToString();
                    perfil = dr["perfil"].ToString();
                    cpf = dr["cpf"].ToString();
                    return true;
                }
            }
            return false;
        }
    }
}
