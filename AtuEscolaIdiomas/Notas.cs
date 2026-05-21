using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace AtuEscolaIdiomas
{
    public partial class Notas : Form
    {

        DAONotas notas;
        AdicionarNota AdicionarNota;
        AtualizarNota AtualizarNota;
        ExcluirNota ExcluirNota;

        public Notas()
        {
            InitializeComponent();
            this.notas = new DAONotas();
            ChamarMetodo(dataGridView1);//Configurar toda a estrutura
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
            ConfigurarDataGrid(datagrid);//Configuro a estrutura
            NomeColunas(datagrid);//Configuro os nomes
            AdicionarDados(datagrid);//Adiciono os dados

        }//fim do método

        public void NomeColunas(DataGridView dataGrid)
        {
            dataGrid.Columns[0].Name = "Código";
            dataGrid.Columns[1].Name = "nota";
            dataGrid.Columns[2].Name = "data";
            dataGrid.Columns[3].Name = "observacao";
        }//fim do método

        public void ConfigurarDataGrid(DataGridView dataGrid)
        {
            dataGrid.AllowUserToAddRows = false;//Não permito que o usuário adicione linhas
            dataGrid.AllowUserToDeleteRows = false;
            dataGrid.AllowUserToResizeColumns = false;
            dataGrid.AllowUserToResizeRows = false;
            dataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


            dataGrid.ColumnCount = 4;
        }//fim do configurar

        public void AdicionarDados(DataGridView dataGrid)
        {
            //Primeira coisa será: PREENCHER O VETOR
            this.notas.PreencherVetor();
            for (int i = 0; i < this.notas.contar; i++)
            {
                dataGrid.Rows.Add(this.notas.codigo[i], this.notas.nota[i], this.notas.dat[i], this.notas.observacao[i]);
            }//fim do for
        }//fim do adicionarDados
        public DataGridView retornarData()
        {
            return dataGridView1;
        }


        private void button2_Click(object sender, EventArgs e)
        {
            AtualizarNota = new AtualizarNota();
            this.Hide();
            AtualizarNota.ShowDialog();
            this.Show();
            dataGridView1.Rows.Clear();
            AdicionarDados(dataGridView1);
        } // BUTTON ATUALIZAR ALUNO

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                dataGridView1.Rows.Clear();
                AdicionarDados(dataGridView1); // recarrega tudo
            }
        } // TEXTBOX CONSULTAR ALUNO

        private void button1_Click(object sender, EventArgs e)
        {
            AdicionarNota = new AdicionarNota();
            this.Hide();
            AdicionarNota.ShowDialog();
            this.Show();
            dataGridView1.Rows.Clear();
            AdicionarDados(dataGridView1);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ExcluirNota = new ExcluirNota();
            this.Hide();
            ExcluirNota.ShowDialog();
            this.Show();
            dataGridView1.Rows.Clear();
            AdicionarDados(dataGridView1);
        } // BUTTON EXCLUIR ALUNO

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        } // BUTTON SAIR

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        } // DATAGRIED

        private void button5_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear(); // limpa o grid

            int codigoBusca = Convert.ToInt32(textBox1.Text);
            this.notas.PreencherVetorPorCodigo(codigoBusca);

            for (int i = 0; i < this.notas.contar; i++)
            {
                dataGridView1.Rows.Add(
                    this.notas.codigo[i],
                    this.notas.nota[i],
                    this.notas.dat[i],
                    this.notas.observacao[i]
                );

            } // BOTAO BUSCAR
        }

        private void Notas_Load(object sender, EventArgs e)
        {

        }
    }
}
