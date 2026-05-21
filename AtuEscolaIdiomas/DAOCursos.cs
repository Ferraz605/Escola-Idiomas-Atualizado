using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;//importando a estrutura de tela

namespace AtuEscolaIdiomas
{
    class DAOCursos
    {
        public MySqlConnection conexao;
        public int[] codigo;
        public string[] nome;
        public int[] cargaHoraria;
        public double[] valor;
        public int[] codigoIdioma;
        public int i;
        public int contar;

        public DAOCursos()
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

        public void InserirCurso(string nome, int cargaHoraria, double valor, int codigoIdioma)
        {
            try
            {
                string dados = $"('', '{nome}', '{cargaHoraria}', '{valor}', '{codigoIdioma}')";
                string comando = $"INSERT INTO curso(codigo, nome, cargaHoraria, valor, idiomaCodigo) VALUES{dados}";
                MySqlCommand sql = new MySqlCommand(comando, this.conexao);
                sql.ExecuteNonQuery();
                MessageBox.Show("Inserido com sucesso!");
            }
            catch (Exception erro)
            {
                MessageBox.Show($"Algo deu errado\n\n {erro}");
            }
        }

        public string Deletar(int codigo)
        {
            try
            {
                string query = $"DELETE FROM curso WHERE codigo = {codigo}";
                MySqlCommand sql = new MySqlCommand(query, this.conexao);
                int resultado = sql.ExecuteNonQuery();
                return resultado > 0 ? "Deletado com sucesso!" : "Nenhum registro encontrado.";
            }
            catch (Exception erro)
            {
                return $"Algo deu errado\n\n{erro.Message}";
            }
        }

        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"UPDATE curso SET {campo} = '{novoDado}' WHERE codigo = {codigo}";
                MySqlCommand sql = new MySqlCommand(query, this.conexao);
                sql.ExecuteNonQuery();
                return "Atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"Algo deu errado\n\n{erro}";
            }
        }

        public void PreencherVetor()
        {
            string query = "SELECT * FROM cursos";
            this.codigo = new int[100];
            this.nome = new string[100];
            this.cargaHoraria = new int[100];
            this.valor = new double[100];
            this.codigoIdioma = new int[100];

            for (i = 0; i < 100; i++)
            {
                this.codigo[i] = 0;
                this.nome[i] = "";
                this.cargaHoraria[i] = 0;
                this.valor[i] = 0;
                this.codigoIdioma[i] = 0;
            }

            MySqlCommand coletar = new MySqlCommand(query, this.conexao);
            MySqlDataReader leitura = coletar.ExecuteReader();

            i = 0;
            this.contar = 0;
            while (leitura.Read())
            {
                this.codigo[i] = Convert.ToInt32(leitura["codigo"]);
                this.nome[i] = leitura["nome"] + "";
                this.cargaHoraria[i] = Convert.ToInt32(leitura["cargaHoraria"] + "");
                this.valor[i] = Convert.ToDouble(leitura["valor"] + "");
                this.codigoIdioma[i] = Convert.ToInt32(leitura["codigoIdioma"] + "");
                i++;
                this.contar++;
            }
            leitura.Close();
        }
    }
}
