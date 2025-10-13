using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Corte_2.Formularios
{
    public partial class FrmString : Form
    {
        public FrmString()
        {
            InitializeComponent();
        }
        private string Contar(int tamaño,string frase)
        {
            return "Faltan" + (tamaño - frase.Length);

        }
        private void FrmString_Load(object sender, EventArgs e)
        {

        }

        private void tbTexto_TextChanged(object sender, EventArgs e)
        {
            lblLetras.Text = Contar(tbTexto.MaxLength, tbTexto.Text);
            Evaluar(ref tbTexto);
        }

        private void Evaluar( ref TextBox tb)
        {
            string texto = tb.Text;
            if (texto.Length <=30)
            {
                tb.ForeColor = Color.Green;

            }
            else if (texto.Length > 30 && texto.Length <= 50)
            {
                tb.ForeColor = Color.Orange;
            }
            else
            {
                tb.ForeColor = Color.Red;
            }
        }
    }
}
