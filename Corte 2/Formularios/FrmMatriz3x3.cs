using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace Corte_2.Formularios
{
    public partial class FrmMatriz3x3 : Form
    {
        int [,] matriz = new int[3, 3];
        int fila = 0;
        int columna = 0;
        public FrmMatriz3x3()
        {
            InitializeComponent();
        }

        private void FrmMatriz3x3_Load(object sender, EventArgs e)
        {

        }
        private String MostrarMatriz()
        {
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Matriz 3x3:");
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        sb.Append($" {matriz[i, j],4} ");
                    }
                    sb.AppendLine();
                }
                return sb.ToString();
            }
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int valor = int.Parse(tbDatos.Text);
            matriz[fila, columna] = valor;
            tbDatos.Clear();
            lblMatriz.Text = MostrarMatriz();
            columna++;
            if (columna == 3)
            {
                columna = 0;
                fila++;
            }
            if (fila == 3)
            {
                MessageBox.Show("Matriz llena");
                btnAgregar.Enabled = false;
            }

            tbDatos.Focus();
        }

        private void lblMatriz_Click(object sender, EventArgs e)
        {

        }
    }
}
