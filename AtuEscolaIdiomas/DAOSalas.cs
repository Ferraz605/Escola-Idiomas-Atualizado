using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using MySql.Data.MySqlClient;

namespace AtuEscolaIdiomas
{
    class DAOSalas
    {
        public MySqlConnection conexao;
        public int[] codigo;
        public string[] nome;
        public string[] curso;
        public int[] professorCodigo;
        public int i;
        public int contar;

        public DAOSalas()
        {
            conexao = new MySqlConnection("server=localhost;DataBase=escolaIdiomas;Uid=root;Password=;Convert Zero DateTime=True");
            try { conexao.Open(); }
            catch (Exception erro)
            {
                MessageBox.Show($"Algo deu errado!\n\n {erro}");
                conexao.Close();
            }
        }

        public void PreencherVetor()
        {
            string query = "SELECT * FROM salas";
            this.codigo = new int[100];
            this.nome = new string[100];
            this.curso = new string[100];
            this.professorCodigo = new int[100];

            for (i = 0; i < 100; i++)
            {
                this.codigo[i] = 0;
                this.nome[i] = "";
                this.curso[i] = "";
                this.professorCodigo[i] = 0;
            }

            MySqlCommand coletar = new MySqlCommand(query, this.conexao);
            MySqlDataReader leitura = coletar.ExecuteReader();

            i = 0; this.contar = 0;
            while (leitura.Read())
            {
                this.codigo[i] = Convert.ToInt32(leitura["codigo"]);
                this.nome[i] = leitura["nome"] + "";
                this.curso[i] = leitura["curso"] + "";
                this.professorCodigo[i] = Convert.ToInt32(leitura["professorCodigo"] + "");
                i++;
                this.contar++;
            }
            leitura.Close();
        }

        public void PreencherVetorPorCodigo(int codigoBusca)
        {
            string query = $"SELECT * FROM salas WHERE codigo = {codigoBusca}";
            this.codigo = new int[100];
            this.nome = new string[100];
            this.curso = new string[100];
            this.professorCodigo = new int[100];

            MySqlCommand coletar = new MySqlCommand(query, this.conexao);
            MySqlDataReader leitura = coletar.ExecuteReader();

            i = 0; this.contar = 0;
            while (leitura.Read())
            {
                this.codigo[i] = Convert.ToInt32(leitura["codigo"]);
                this.nome[i] = leitura["nome"] + "";
                this.curso[i] = leitura["curso"] + "";
                this.professorCodigo[i] = Convert.ToInt32(leitura["professorCodigo"] + "");
                i++;
                this.contar++;
            }
            leitura.Close();
        }

        public void InserirSala(string nome, string curso, int professorCodigo)
        {
            try
            {
                string dados = $"('', '{nome}', '{curso}', '{professorCodigo}')";
                string comando = $"INSERT INTO salas(codigo, nome, curso, professorCodigo) VALUES{dados}";
                MySqlCommand sql = new MySqlCommand(comando, this.conexao);
                sql.ExecuteNonQuery();
                MessageBox.Show("Inserido com sucesso!");
            }
            catch (Exception erro)
            {
                MessageBox.Show($"Algo deu errado\n\n {erro}");
            }
        }

        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"UPDATE salas SET {campo} = '{novoDado}' WHERE codigo = {codigo}";
                MySqlCommand sql = new MySqlCommand(query, this.conexao);
                sql.ExecuteNonQuery();
                return "Atualizado com sucesso!";
            }
            catch (Exception erro) { return $"Algo deu errado\n\n{erro}"; }
        }

        public string Deletar(int codigo)
        {
            try
            {
                string query = $"DELETE FROM salas WHERE codigo = {codigo}";
                MySqlCommand sql = new MySqlCommand(query, this.conexao);
                int resultado = sql.ExecuteNonQuery();
                return resultado > 0 ? "Deletado com sucesso!" : "Nenhum registro encontrado.";
            }
            catch (Exception erro) { return $"Algo deu errado\n\n{erro.Message}"; }
        }
    }
}