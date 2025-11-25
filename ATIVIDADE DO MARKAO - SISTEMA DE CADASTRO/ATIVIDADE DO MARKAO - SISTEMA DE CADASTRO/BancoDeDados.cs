using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace SistemaCadastroPOO
{
    public class BancoDeDados
    {
        private string conexaoString = "Server=localhost;Database=sistema_cadastro;Uid=root;Pwd=;";

        public void SalvarUsuario(string nome, string email)
        {
            using (MySqlConnection conexao = new MySqlConnection(conexaoString))
            {
                conexao.Open();
                string sql = "INSERT INTO usuarios (nome, email) VALUES (@nome, @email)";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@nome", nome);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Usuario> BuscarTodos()
        {
            List<Usuario> lista = new List<Usuario>();

            using (MySqlConnection conexao = new MySqlConnection(conexaoString))
            {
                conexao.Open();
                string sql = "SELECT * FROM usuarios";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                using (MySqlDataReader leitor = cmd.ExecuteReader())
                {
                    while (leitor.Read())
                    {
                        Usuario u = new Usuario(
                            leitor.GetInt32("id"),
                            leitor.GetString("nome"),
                            leitor.GetString("email")
                        );
                        lista.Add(u);
                    }
                }
            }
            return lista;
        }
    }
}