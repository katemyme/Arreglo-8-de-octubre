using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Corte_2
{
    public partial class FrmVector : Form
    {
        Vector vector = new Vector();
        public FrmVector()
        {
            InitializeComponent();
        }

        private void FrmVector_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            vector.Agregar(int.Parse(tbNotas.Text));
            lblmsn.Text = vector.show();
            tbNotas.Clear();
            tbNotas.Focus();
        }
    }
}
