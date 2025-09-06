using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3OLIDTS_RodrigoNandayapa_04._1C
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Obtener valores de los TextBox
            string nombre = tbNombre.Text.Trim();
            string apellidos = tbApellidos.Text.Trim();
            string tel = tbTelefono.Text.Trim();
            string edad = tbEdad.Text.Trim();
            string estatura = tbEstatura.Text.Trim();

            // Determinar genero
            string genero = rbFemenino.Checked ? "Femenino" :
                            rbMasculino.Checked ? "Masculino" : "No especificado";

            // Crear cadena de datos formateada
            string datos =
                $"Nombre: {nombre}\r\n" +
                $"Apellidos: {apellidos}\r\n" +
                $"Telefono: {tel}\r\n" +
                $"Edad: {edad}\r\n" +
                $"Estatura: {estatura}\r\n" +
                $"Genero: {genero}\r\n";

            // Ruta del archivo
            string ruta = @"C:\Users\rodri\Downloads\3OLIDTS.txt";

            try
            {
                // Escribir en el archivo (Append = true)
                using (StreamWriter writer = new StreamWriter(ruta, true))
                {
                    writer.WriteLine(datos);
                }

                // Mostrar mensaje de confirmacion
                MessageBox.Show(datos, "Valores guardados",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar los datos:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            tbNombre.Clear();
            tbApellidos.Clear();
            tbTelefono.Clear();
            tbEdad.Clear();
            tbEstatura.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;
        }
    }
}
