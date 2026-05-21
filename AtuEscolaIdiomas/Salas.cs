using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AtuEscolaIdiomas
{
    public partial class Salas : Form
    {
        DAOSalas DAOSalas;
        AdicionarSala AdicionarSala;
        AtualizarSala AtualizarSala;
        ExcluirSala ExcluirSala;
        public Salas()
        {
            InitializeComponent();
            this.DAOSalas = new DAOSalas();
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
            dataGrid.ColumnCount = 4;
        }

        public void NomeColunas(DataGridView dataGrid)
        {
            dataGrid.Columns[0].Name = "Código";
            dataGrid.Columns[1].Name = "Nome";
            dataGrid.Columns[2].Name = "Curso";
            dataGrid.Columns[3].Name = "Cód. Professor";
        }

        public void AdicionarDados(DataGridView dataGrid)
        {
            this.DAOSalas.PreencherVetor();
            for (int i = 0; i < this.DAOSalas.contar; i++)
            {
                dataGrid.Rows.Add(this.DAOSalas.codigo[i], this.DAOSalas.nome[i], this.DAOSalas.curso[i], this.DAOSalas.professorCodigo[i]);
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
            this.DAOSalas.PreencherVetorPorCodigo(codigoBusca);
            for (int i = 0; i < this.DAOSalas.contar; i++)
            {
                dataGridView1.Rows.Add(this.DAOSalas.codigo[i], this.DAOSalas.nome[i], this.DAOSalas.curso[i], this.DAOSalas.professorCodigo[i]);
            }

        } // BUTTON BUSCAR

        private void button1_Click(object sender, EventArgs e)
        {
            AdicionarSala = new AdicionarSala();
            this.Hide();
            AdicionarSala.ShowDialog();
            this.Show();
            dataGridView1.Rows.Clear();
            AdicionarDados(dataGridView1);
        } // BUTTON ADICIONAR

        private void button2_Click(object sender, EventArgs e)
        {
            AtualizarSala = new AtualizarSala();
            this.Hide();
            AtualizarSala.ShowDialog();
            this.Show();
            dataGridView1.Rows.Clear();
            AdicionarDados(dataGridView1);
        } // BUTTON ATUALIZAR

        private void button3_Click(object sender, EventArgs e)
        {
            ExcluirSala = new ExcluirSala();
            this.Hide();
            ExcluirSala.ShowDialog();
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

        } // DATAGRIEDVIEW
    }
}
