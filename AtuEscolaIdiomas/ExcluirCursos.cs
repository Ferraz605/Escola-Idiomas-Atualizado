using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AtuEscolaIdiomas
{
    public partial class ExcluirCursos : Form
    {
        DAOCursos DAOCursos;
        public ExcluirCursos()
        {
            DAOCursos = new DAOCursos();
            InitializeComponent();
            button1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button3.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button3.FlatAppearance.MouseDownBackColor = Color.Transparent;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        } // TEXTBOX CODIGO

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox3.Text == "")
            {
                MessageBox.Show("Preencha o Campo");
            }
            else
            {
                int codigo = Convert.ToInt32(textBox3.Text);

                string msg = this.DAOCursos.Deletar(codigo);
                MessageBox.Show(msg);

                LimparCampos();
            } // TEXTBOX EXCLUIR
        }

        public void LimparCampos()
        {
            textBox3.Text = "";
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        } // TEXTBOX VOLTAR
    }
}
