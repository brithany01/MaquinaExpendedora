using MaquinaExpendedora.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace MaquinaExpendedora
{
    public partial class Form1 : Form
    {
        decimal precioActual = 0;
        decimal totalActual = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void lbl5_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;

            progressBar2.Minimum = 0;
            progressBar2.Maximum = 100;
            progressBar2.Value = 0;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            txtnumero.Text += "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            txtnumero.Text += "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            txtnumero.Text += "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            txtnumero.Text += "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            txtnumero.Text += "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            txtnumero.Text += "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            txtnumero.Text += "7";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtnumero.Text += "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            txtnumero.Text += "9";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            txtnumero.Text += "0";
        }

        private void Cancelar_Click(object sender, EventArgs e)
        {
            txtnumero.Clear();

        }
        private void CalcularTotal()
        {
            totalActual = precioActual * Numericup.Value;
            lbltotal.Text = totalActual.ToString("0.00");
        }
        private void BuscarProducto(string codigo)
        {
            using (var db = new MaquinaExpendedoraEntities())
            {
                int cod = Convert.ToInt32(codigo);

                var producto = db.Productos
                                 .FirstOrDefault(p => p.Id == cod);

                if (producto != null)
                {
                    Producto.Text = producto.Nombre;

                    precioActual = producto.Precio;
                    lblprecio.Text = precioActual.ToString("0.00");

                    lblcodigo.Text = producto.Id.ToString();

                    Picproductos.Image = Image.FromFile(
                        Path.Combine(Application.StartupPath, "Imagenes", producto.ImagenClave)
                    );

                    Picproductos.SizeMode = PictureBoxSizeMode.StretchImage;

                    CalcularTotal();
                }
                else
                {
                    MessageBox.Show("Producto no encontrado");
                    txtnumero.Clear();

                }
                }
            }
        

        private void Aceptar_Click(object sender, EventArgs e)
        {
    
            if (string.IsNullOrWhiteSpace(txtnumero.Text))
            {
                MessageBox.Show("Ingrese el código del producto");
                return;
            }
            BuscarProducto(txtnumero.Text);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEfectivo.Text))
            {
                MessageBox.Show("Ingrese el efectivo");
                return;
            }

            decimal efectivo;

            if (!decimal.TryParse(txtEfectivo.Text, out efectivo))
            {
                MessageBox.Show("Monto inválido");
                return;
            }

            if (efectivo < totalActual)
            {
                MessageBox.Show("Efectivo insuficiente");
                return;
            }

            decimal devuelta = efectivo - totalActual;
            lblDevuelta.Text = devuelta.ToString("0.00");

            progressBar1.Value = 0;
            timer1.Interval = 50; 
            timer1.Start();

            progressBar2.Value = 0;
            timer1.Interval = 20;
            timer1.Start();

            if (progressBar1.Value == 1)
            {
                progressBar1.Style = ProgressBarStyle.Continuous;
                progressBar1.ForeColor = Color.Green;

                progressBar2.Value = 0;
                timer1.Interval = 20;  
                timer1.Start();
            }
        }
    

        private void Numericup_ValueChanged(object sender, EventArgs e)
        {
            CalcularTotal();
        }

        private void button3_Click(object sender, EventArgs e)
        {
 
            Producto.Text = "";
            lblprecio.Text = "0.00";
            lbltotal.Text = "0.00";
            lblcodigo.Text = "";
            lblDevuelta.Text = "0.00";
            txtnumero.Clear();
            txtEfectivo.Clear();

            Numericup.Value = 1;

            Picproductos.Image = null;

            progressBar1.Value = 0;
            progressBar2.Value = 0;

            precioActual = 0;
            totalActual = 0;
           
    }

        private void timer1_Tick(object sender, EventArgs e)
        {
            
            if (progressBar1.Value < 100)
            {
                progressBar1.Value += 2;
            }
            else if (progressBar2.Value < 100)
            {
               
                progressBar2.Value += 10;
            }
            else
            {
                timer1.Stop();
                MessageBox.Show("Gracias por su compra!!");
            }
        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            frm.Show();
            this.Hide(); // Oculta la máquina
        }

        private void lblDevuelta_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void lbl16_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void lbl15_Click(object sender, EventArgs e)
        {

        }

        private void lbl14_Click(object sender, EventArgs e)
        {

        }

        private void lbl13_Click(object sender, EventArgs e)
        {

        }

        private void lbl12_Click(object sender, EventArgs e)
        {

        }

        private void lbl11_Click(object sender, EventArgs e)
        {

        }

        private void lbl10_Click(object sender, EventArgs e)
        {

        }

        private void lbl9_Click(object sender, EventArgs e)
        {

        }

        private void lbl8_Click(object sender, EventArgs e)
        {

        }

        private void lbl7_Click(object sender, EventArgs e)
        {

        }

        private void lbl6_Click(object sender, EventArgs e)
        {

        }

        private void os_Click(object sender, EventArgs e)
        {

        }

        private void Charlotte_Click(object sender, EventArgs e)
        {

        }

        private void Loreal_Click(object sender, EventArgs e)
        {

        }

        private void Maybelline_Click(object sender, EventArgs e)
        {

        }

        private void Benefit_Click(object sender, EventArgs e)
        {

        }

        private void RareBeauty_Click(object sender, EventArgs e)
        {

        }

        private void Nars_Click(object sender, EventArgs e)
        {

        }

        private void LauraMercier_Click(object sender, EventArgs e)
        {

        }

        private void lys_Click(object sender, EventArgs e)
        {

        }

        private void Bcharlotte_Click(object sender, EventArgs e)
        {

        }

        private void elf_Click(object sender, EventArgs e)
        {

        }

        private void Rcharlotte_Click(object sender, EventArgs e)
        {

        }

        private void progressBar2_Click(object sender, EventArgs e)
        {

        }
    }
}






