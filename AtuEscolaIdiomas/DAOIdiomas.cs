using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using MySql.Data.MySqlClient;

namespace AtuEscolaIdiomas
{
    class DAOIdiomas
    {
        public MySqlConnection conexao;
        public int[] codigo;
        public string[] titulo;
        public int i;
        public int contar;

        public DAOIdiomas()
        {
            conexao = new MySqlConnection("server=localhost;DataBase=escolaIdiomas;Uid=root;Password=;Convert Zero DateTime=True");
            try
            {
                conexao.Open();
            }
            catch (Exception erro)
            {
                MessageBox.Show($"Algo deu errado!\n\n {erro}");
                conexao.Close();
            }
        }

        public void PreencherVetor()
        {
            string query = "SELECT * FROM idioma";
            this.codigo = new int[100];
            this.titulo = new string[100];

            for (i = 0; i < 100; i++)
            {
                this.codigo[i] = 0;
                this.titulo[i] = "";
            }

            MySqlCommand coletar = new MySqlCommand(query, this.conexao);
            MySqlDataReader leitura = coletar.ExecuteReader();

            i = 0;
            this.contar = 0;
            while (leitura.Read())
            {
                this.codigo[i] = Convert.ToInt32(leitura["codigo"]);
                this.titulo[i] = leitura["titulo"] + "";
                i++;
                this.contar++;
            }
            leitura.Close();
        }

        public void PreencherVetorPorCodigo(int codigoBusca)
        {
            string query = $"SELECT * FROM idioma WHERE codigo = {codigoBusca}";
            this.codigo = new int[100];
            this.titulo = new string[100];

            MySqlCommand coletar = new MySqlCommand(query, this.conexao);
            MySqlDataReader leitura = coletar.ExecuteReader();

            i = 0;
            this.contar = 0;
            while (leitura.Read())
            {
                this.codigo[i] = Convert.ToInt32(leitura["codigo"]);
                this.titulo[i] = leitura["titulo"] + "";
                i++;
                this.contar++;
            }
            leitura.Close();
        }
    }
}
