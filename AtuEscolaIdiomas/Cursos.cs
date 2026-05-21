using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AtuEscolaIdiomas
{
    public partial class Cursos : Form
    {
        DAOIdiomas idiomas;
        AdicionarCurso adicionarCurso;
        AtualizarCursos atualizarCursos;
        ExcluirCursos excluirCurso;

        public Cursos()
        {
            InitializeComponent();
            this.idiomas = new DAOIdiomas();
            ChamarMetodo(dataGridView1);
            button1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button2.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button2.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button3.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button3.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button4.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button4.FlatAppearance.MouseDownBackColor = Color.Transparent;
        }

        public void ChamarMetodo(DataGridView datagrid)
        {
            ConfigurarDataGrid(datagrid);
            NomeColunas(datagrid);
            AdicionarDados(datagrid);
        }

        public void ConfigurarDataGrid(DataGridView dataGrid)
        {
            dataGrid.AllowUserToAddRows = false;
            dataGrid.AllowUserToDeleteRows = false;
            dataGrid.AllowUserToResizeColumns = false;
            dataGrid.AllowUserToResizeRows = false;
            dataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGrid.ColumnCount = 2;
        }

        public void NomeColunas(DataGridView dataGrid)
        {
            dataGrid.Columns[0].Name = "Código";
            dataGrid.Columns[1].Name = "Título";
        }

        public void AdicionarDados(DataGridView dataGrid)
        {
            this.idiomas.PreencherVetor();
            for (int i = 0; i < this.idiomas.contar; i++)
            {
                dataGrid.Rows.Add(this.idiomas.codigo[i], this.idiomas.titulo[i]);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                dataGridView1.Rows.Clear();
                AdicionarDados(dataGridView1);
            }
        } // TEXTBOX BUSCAR

        private void button5_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            int codigoBusca = Convert.ToInt32(textBox1.Text);
            this.idiomas.PreencherVetorPorCodigo(codigoBusca);
            for (int i = 0; i < this.idiomas.contar; i++)
            {
                dataGridView1.Rows.Add(this.idiomas.codigo[i], this.idiomas.titulo[i]);
            }
        } // BUTTON BUSCAR

        private void button1_Click(object sender, EventArgs e)
        {
            adicionarCurso = new AdicionarCurso();
            this.Hide();
            adicionarCurso.ShowDialog();
            this.Show();
            dataGridView1.Rows.Clear();
            AdicionarDados(dataGridView1);

        } // BUTTON ADICIONAR 

        private void button2_Click(object sender, EventArgs e)
        {
            atualizarCursos = new AtualizarCursos();
            this.Hide();
            atualizarCursos.ShowDialog();
            this.Show();
            dataGridView1.Rows.Clear();
            AdicionarDados(dataGridView1);
        } // BUTTON ATUALIZAR

        private void button3_Click(object sender, EventArgs e)
        {
            excluirCurso = new ExcluirCursos();
            this.Hide();
            excluirCurso.ShowDialog();
            this.Show();
            dataGridView1.Rows.Clear();
            AdicionarDados(dataGridView1);
        } // BUTTON EXCLUIR

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        } // BUTTON SAIR

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        } // DATAGRIED
    }
}
