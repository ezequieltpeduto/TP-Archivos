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

namespace TP_Archivos
{
    public partial class Form1 : Form
    {
        string ruta = @"C:\DatosTP\archivo.txt";
        string rutaAux = @"C:\DatosAuxTP\archivoAux.txt";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Listar();

        }

        private void Listar()
        {
            listBox1.Items.Clear();

            if (File.Exists(ruta))
            {
                StreamReader lector = new StreamReader(ruta);
                string reg;

                while (lector.Peek() > -1)
                {
                    reg = lector.ReadLine();
                    listBox1.Items.Add(reg);
                }

                lector.Close();
            }

        }

        private void button1_Click(object sender, EventArgs e) 
        {
            
            FileStream archivo = new FileStream(ruta, FileMode.Append);
            StreamWriter EscritorArchivo = new StreamWriter(archivo);
            string reg;
            reg = textBox1.Text + ";" + textBox2.Text + ";" + textBox3.Text;
            reg = String.Format("{0};{1};{2}", textBox1.Text, textBox2.Text, textBox3.Text);
            EscritorArchivo.WriteLine(reg);
            EscritorArchivo.Close();
            archivo.Close();
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox1.Focus();
            Listar();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FileStream archivo = new FileStream(ruta, FileMode.Open);
            FileStream archivoAux = new FileStream(rutaAux, FileMode.Create);
            StreamReader LectorArchivo = new StreamReader(archivo);
            StreamWriter EscritorArchivoAux = new StreamWriter(archivoAux);
            String[] VectorRegAux = new String[0];
            string reg;
            string legajo;

            while (LectorArchivo.Peek() > -1)
            {
                reg = LectorArchivo.ReadLine();
                VectorRegAux = reg.Split(';');
                legajo = VectorRegAux[0];
                if (legajo != textBox1.Text)
                {
                    EscritorArchivoAux.WriteLine(reg);
                }
            }
            //CIERRO ARCHIVOS
            LectorArchivo.Close();
            archivo.Close();
            EscritorArchivoAux.Close();
            archivoAux.Close();
            //PISO EL ARCHIVO ORIGINAL CON EL AUX
            File.Delete(ruta);
            File.Move(rutaAux, ruta);
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox1.Focus();
            Listar();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FileStream archivo = new FileStream(ruta, FileMode.Open);
            FileStream archivoAux = new FileStream(rutaAux, FileMode.Create);
            StreamReader LectorArchivo = new StreamReader(archivo);
            StreamWriter EscritorArchivoAux = new StreamWriter(archivoAux);
            String[] VectorRegAux = new String[0];
            string reg = "";
            string legajo;
            while (LectorArchivo.Peek() > -1)
            {
                reg = LectorArchivo.ReadLine();
                VectorRegAux = reg.Split(';');
                legajo = VectorRegAux[0];
                if (legajo == textBox1.Text)
                {
                    reg = String.Format("{0};{1};{2}", textBox1.Text, textBox2.Text, textBox3.Text);
                }
                EscritorArchivoAux.WriteLine(reg);
            }
            LectorArchivo.Close();
            archivo.Close();
            EscritorArchivoAux.Close();
            archivoAux.Close();
            //PISO EL ARCHIVO AORIGINAL CON EL AUX
            File.Delete(ruta);
            File.Move(rutaAux, ruta);
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox1.Focus();
            Listar();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void listBox1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                string seleccionado = listBox1.SelectedItem.ToString();
                string[] vector = seleccionado.Split(';');

                textBox1.Text = vector[0];
                textBox2.Text = vector[1];
                textBox3.Text = vector[2];
            }
        }
    }
    
}
