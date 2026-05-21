using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AtuEscolaIdiomas
{
    public partial class AtualizarSala : Form
    {
        DAOSalas DAOsalas;
        public AtualizarSala()
        {
            this.DAOsalas = new DAOSalas();
            InitializeComponent();
            button1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button3.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button3.FlatAppearance.MouseDownBackColor = Color.Transparent;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        } // TEXTBOX CODIGO

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        } // TEXTBOX NOME

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        } //TEXTBOX CURSO

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        } // TEXTBOX CODIGO PROF

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Informe o código da sala!");
                return;
            }

            int codigo = Convert.ToInt32(textBox1.Text);

            if (textBox2.Text != "")
                MessageBox.Show(this.DAOsalas.Atualizar(codigo, "nome", textBox2.Text));

            if (textBox3.Text != "")
                MessageBox.Show(this.DAOsalas.Atualizar(codigo, "curso", textBox3.Text));

            if (textBox4.Text != "")
                MessageBox.Show(this.DAOsalas.Atualizar(codigo, "professorCodigo", textBox4.Text));

            LimparCampos();
        } // BUTTON ATUALIZAR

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
