using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace EstructuraDinamica.Formularios
{
    public partial class FrmPilas : Form
    {
        Stack<int> pila = new Stack<int>(); // Creación de la pila
        public FrmPilas()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int elemento = int.Parse(tbNumero.Text);
            pila.Push(elemento); //Agregar un elemento a la pila
            lblPila.Text = MostrarElementos();
            tbNumero.Clear();
            tbNumero.Focus();

        }

        private String MostrarElementos()
        {
            string msn = "";

            foreach (int i in pila)
            {
                msn += " " + i.ToString() + " |";
            }
            return msn;
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            try
            {
                pila.Pop();
                lblPila.Text = MostrarElementos();
            }catch (InvalidOperationException)
            {
                MessageBox.Show("Estimado usuario, no se puede eliminar elementos porque la pila está vacía", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void btnLastElement_Click(object sender, EventArgs e)
        {
            //try
            //{
               // int ultimo = pila.Peek();
               // lblPila.Text = $"El último elemento es: {ultimo}";
            //}
            //catch (InvalidOperationException)
            //{
              //  MessageBox.Show("Estimado usuario, no se puede mostrar el último elemento /porque la pila está vacía", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
           // }
            try
            {
                MessageBox.Show($"{pila.Peek()}", "Último elemento ingresado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }catch(InvalidOperationException)
            {
                MessageBox.Show("Pila vacía", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
