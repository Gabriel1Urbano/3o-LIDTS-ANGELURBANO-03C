using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3o_LIDTS_ANGELURBANO_03C
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //Agregar controladores de eventos TextChanged a los campos
            /*tbNombres.TextChanged += ValidarNombres;
            tbApellidos.TextChanged += ValidarApellidos;
            tbEstatura.TextChanged += ValidarEstatura;
            tbEdad.TextChanged += ValidarEdad;//Marca error, falta agregarle
            tbTelefono.Leave += ValidarTelefono;*/

        }
        private bool EsEnteroValido(string valor)
        {
            int resultado;
            return int.TryParse(valor, out resultado);
            //return false;
        }
        private bool EsDecimalValido(string valor)
        {
            decimal resultado;
            return decimal.TryParse(valor, out resultado);
        }
        private bool EsEnteroValidoDe10Digitos(string valor)
        {
            long resultado;
            return long.TryParse(valor, out resultado) && valor.Length == 10;
        }
        private bool EsTextoValido(string valor)
        {
            return Regex.IsMatch(valor, @"^[A-Za-z\s]+$");//Solo letras y espacios
        }
        private void ValidarNombres(object sender, EventArgs e)
        {
            TextBox textbox = (TextBox)sender;
            if (!EsTextoValido(textbox.Text))
            {
                MessageBox.Show("Por favor ingrese un nombre valido (solo letras y espacios).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textbox.Clear();
            }
        }

        private void btLimpiar_Click(object sender, EventArgs e)
        {
            tbApellidos.Clear();
            tbNombres.Clear();
            tbEdad.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;
        }

        private void btGuardar_Click(object sender, EventArgs e)
        {
            //Obtener los datos de los textbox
            string nombres = tbNombres.Text;
            string apellidos = tbApellidos.Text;
            string tel = tbTelefono.Text;
            string edad = tbEdad.Text;
            string estatura = tbEstatura.Text;
            string genero = "";
            if (rbFemenino.Checked)
            {
                genero = "Femenino";
            }
            else if (rbMasculino.Checked)
            {
                genero = "Masculino";
            }
            string datos = $"Nombre : {nombres}\n\rApellidos : {apellidos}\r\n" +
                $"Telefono : {tel}\r\nEstatura : {estatura}\r\n" +
                $"Edad : {edad}\r\nGenero : {genero}\r\n";

            //string ruta "@"C:\Users\Gabriel\download\3OLIDTS2025.txt"
            //string ruta = @"C:\Users\Gabriel\download\3OLIDTS2025.txt";
            string ruta = @"C:\Users\Gabriel\download";
            bool archivoExiste = File.Exists(ruta);
            using (StreamWriter writer = new StreamWriter(ruta, true))
            {
                if (archivoExiste)
                {
                    writer.WriteLine();
                }
                writer.WriteLine(datos);

            }
            MessageBox.Show(datos, "Valores ingresados",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
