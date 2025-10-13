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
    public partial class FrmMatriz4x4 : Form
    {
        int[,] matriz = new int[4, 4];
        int fila = 0;
        int columna = 0;
        public FrmMatriz4x4()
        {
            InitializeComponent();
        }

        private void FrmMatriz4x4_Load(object sender, EventArgs e)
        {
        }


        private void lblMatriz_Click(object sender, EventArgs e)
        {

        }
        private string MostrarMatriz()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Matriz 3x3:");
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    sb.Append($" {matriz[i, j],4} ");
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int valor = int.Parse(tbDato4x4.Text);
            matriz[fila, columna] = valor;
            tbDato4x4.Clear();
            lblMatriz.Text = MostrarMatriz();
            columna++;
            if (columna == 4)
            {
                columna = 0;
                fila++;
            }
            if (fila == 4)
            {
                MessageBox.Show("Matriz llena");
                btnAgregar.Enabled = false;
            }

            tbDato4x4.Focus();
        }
    }
}

