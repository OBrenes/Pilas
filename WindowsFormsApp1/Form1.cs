using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                    string.IsNullOrWhiteSpace(txtApellido.Text) ||
                    string.IsNullOrWhiteSpace(txtCargo.Text) ||
                    string.IsNullOrWhiteSpace(txtSalario.Text))
                {
                    lblMensaje.Text = "⚠️ Todos los campos son obligatorios.";
                    return;
                }

                if (!decimal.TryParse(txtSalario.Text, out decimal salario))
                {
                    lblMensaje.Text = "❌ El salario debe ser un número válido.";
                    return;
                }

                Empleado nuevo = new Empleado
                {
                    Nombre = txtNombre.Text,
                    Apellido = txtApellido.Text,
                    Cargo = txtCargo.Text,
                    Salario = salario
                };

                pilaEmpleados.Push(nuevo);
                lblMensaje.Text = "✅ Empleado agregado correctamente.";

                ActualizarLista();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = $"Error: {ex.Message}";
            }
        }
        }

        private void btnVerTope_Click(object sender, EventArgs e)
        {
            {
                if (pilaEmpleados.Count > 0)
                {
                    var tope = pilaEmpleados.Peek();
                    lblMensaje.Text = $"👤 Tope: {tope.NombreCompleto}";
                }
                else
                {
                    lblMensaje.Text = "⚠️ La pila está vacía.";
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (pilaEmpleados.Count > 0)
            {
                var eliminado = pilaEmpleados.Pop();
                lblMensaje.Text = $"🗑️ Eliminado: {eliminado.NombreCompleto}";
                ActualizarLista();
            }
            else
            {
                lblMensaje.Text = "⚠️ La pila está vacía.";
            }
        }
    }
    }
}
