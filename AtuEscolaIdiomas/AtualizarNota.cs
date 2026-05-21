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
    public partial class AtualizarNota : Form
    {
        DAONotas notas;

        public AtualizarNota()
        {
            InitializeComponent();
            this.notas = new DAONotas();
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

        } // TEXTBOX NOTA

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        } // TEXTBOX DATA

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        } // TEXTBOX OBSERVACAO

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "")
            {
                MessageBox.Show("Preencha os campos!");
                return;
            }

            int codigo = Convert.ToInt32(textBox1.Text);
            decimal nota = Convert.ToDecimal(textBox2.Text);
            DateTime dat = Convert.ToDateTime(textBox3.Text);
            string observacao = textBox4.Text;

            this.notas.Atualizar(codigo, "nota", nota.ToString());
            this.notas.Atualizar(codigo, "dat", dat.ToString("yyyy-MM-dd"));
            this.notas.Atualizar(codigo, "observacao", observacao);
            MessageBox.Show("Atualizado com sucesso!");

            LimparCampos();
        } // BUTTON ADICIONAR

        public void LimparCampos()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
        }// fim do método limpar

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        } // BUTTON VOLTARs

        private void AtualizarNota_Load(object sender, EventArgs e)
        {

        }
    }
}
