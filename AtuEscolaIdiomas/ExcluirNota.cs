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
    public partial class ExcluirNota : Form
    {
        DAONotas notas;

        public ExcluirNota()
        {
            this.notas = new DAONotas();
            InitializeComponent();
            button1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button3.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button3.FlatAppearance.MouseDownBackColor = Color.Transparent;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        } // TEXTBOX EXCLUIR

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox3.Text == "")
            {
                MessageBox.Show("Preencha o Campo");
            }
            else
            {
                int codigo = Convert.ToInt32(textBox3.Text);

                string msg = this.notas.Deletar(codigo);
                MessageBox.Show(msg);

                LimparCampos();
            } // BUTTON EXCLUIR
        }
        public void LimparCampos()
        {
            textBox3.Text = "";
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        } // BUTTON VOLTAR
    }
}
