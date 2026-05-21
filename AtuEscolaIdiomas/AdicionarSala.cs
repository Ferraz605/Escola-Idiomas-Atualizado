using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AtuEscolaIdiomas
{
    public partial class AdicionarSala : Form
    {
        DAOSalas DAOSalas;
        public AdicionarSala()
        {
            InitializeComponent();
            button1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button3.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button3.FlatAppearance.MouseDownBackColor = Color.Transparent;
            DAOSalas = new DAOSalas();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        } // TEXTBOX NOME

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        } // TEXTBOX CURSO

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        } // TEXTBOX CODIGO PROFESSOR

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "")
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            string nome = textBox1.Text;
            string curso = textBox2.Text;
            int professorCodigo = Convert.ToInt32(textBox3.Text);

            DAOSalas.InserirSala(nome, curso, professorCodigo);
            LimparCampos();
        } // BUTTON ADICIONAR

        public void LimparCampos()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
        }



        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        } // BUTTON VOLTAR
    }
}
