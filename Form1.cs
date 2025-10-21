using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2._8
{
    public partial class Form1 : Form
    {
        ColaEnteros cola;
        public Form1()
        {
            InitializeComponent();
            cola = new ColaEnteros(5);
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                int numero = int.Parse(txtNumero.Text);
                cola.Insertar(numero);
                MessageBox.Show($"Número {numero} insertado correctamente.");
                txtNumero.Clear();
                MostrarCola();
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor ingresa un número válido.");
            }
            catch (ColaEnteros.ColaLlenaException ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                int eliminado = cola.Eliminar();
                MessageBox.Show($"Se eliminó: {eliminado}");
                MostrarCola();
            }
            catch (ColaEnteros.ColaVaciaException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            MostrarCola();
        }

        private void MostrarCola()
        {
            lstCola.Items.Clear();
            List<int> elementos = cola.ObtenerElementos();

            if (elementos.Count == 0)
                lstCola.Items.Add("Cola vacía");
            else
                foreach (int n in elementos)
                    lstCola.Items.Add(n);
        }
    }
}
    
