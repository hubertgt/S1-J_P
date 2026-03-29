using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace S1_JP
{
    public partial class Form1 : Form
    {
        private Lista listaSimple;
        public Form1()
        {
            InitializeComponent();
            listaSimple=new Lista();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtNumero.Text, out int valor))
            {
                listaSimple.InsertarAlFinal(valor);
                listaSimple.ActualizarListBox(listBox1);
                txtNumero.Clear();
                txtNumero.Focus();
            }
            else
            {
                MessageBox.Show("Por favor, ingrese un número entero válido. ", "Entrada Inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumero.Clear();
                txtNumero.Focus();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if(int.TryParse(txtNumero.Text, out int valor))
            {
                listaSimple.Eliminar(valor);
                listaSimple.ActualizarListBox(listBox1);
                txtNumero.Clear();
                txtNumero.Focus();
            }
            else
            {
                MessageBox.Show("Por favor, ingrese el número que desea eliminar. ", "Entrada Inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumero.Clear();
                txtNumero.Focus();
            }
        }
    }
}
