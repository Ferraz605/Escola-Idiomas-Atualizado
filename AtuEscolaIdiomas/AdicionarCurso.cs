using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AtuEscolaIdiomas
{
    public partial class AdicionarCurso : Form
    {
        DAOCursos cursos;

        public AdicionarCurso()
        {
            InitializeComponent();
            this.cursos = new DAOCursos();
            button1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button3.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button3.FlatAppearance.MouseDownBackColor = Color.Transparent;

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        } // TEXTBOX NOME

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        } // TEXTBOX CARGAHORARIA

        private void AdicionarCurso_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        } // TEXTBOX VALOR

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        } // TEXTBOX CODIGOIDIOMA

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "")
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            string nome = textBox1.Text;
            int cargaHoraria = Convert.ToInt32(textBox2.Text);
            double valor = Convert.ToDouble(textBox3.Text);
            int codigoIdioma = Convert.ToInt32(textBox4.Text);

            this.cursos.InserirCurso(nome, cargaHoraria, valor, codigoIdioma);
            LimparCampos();

        } // BUTTON ADICIONAR

        public void LimparCampos()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
        }


        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        } // BUTTON VOLTAR
    }
}
