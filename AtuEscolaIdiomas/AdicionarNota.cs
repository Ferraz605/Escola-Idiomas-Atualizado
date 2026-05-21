using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AtuEscolaIdiomas
{
    public partial class AdicionarNota : Form
    {
        DAONotas notas;
        Notas notass;
        public AdicionarNota()
        {

            this.notas = new DAONotas();
            InitializeComponent();
            button1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button3.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button3.FlatAppearance.MouseDownBackColor = Color.Transparent;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        } // TEXTBOX NOTAS

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        } // TEXTBOX DATA

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        } // TEXTBOX OBSERVACAO

        private void button3_Click(object sender, EventArgs e)
        {
            if ((textBox1.Text == "") || (textBox2.Text == "") || (textBox3.Text == ""))
            {
                MessageBox.Show("Preencha os Campos");
            }
            else
            {
                decimal nota = Convert.ToDecimal(textBox1.Text);
                DateTime dat = Convert.ToDateTime(textBox2.Text);
                string observacao = textBox3.Text;
                // INSERIR DENTRO DO BANCO
                this.notas.InserirNotas(nota, dat, observacao);
                // limpar os campos
                LimparCampos();
            } // BOTAO ADICIONAR
        }

         public void LimparCampos()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        } // BOTAO VOLTAR
    }
}
