using MaquinaExpendedora.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MaquinaExpendedora
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            using (var db = new MaquinaExpendedoraEntities())
            {
                var lista = db.Productos.ToList();

                comboBox1.DataSource = null;
                comboBox1.DataSource = lista;
                comboBox1.DisplayMember = "Nombre";
                comboBox1.ValueMember = "Id";
            }

            comboBox1.SelectedIndex = -1; 
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                var producto = comboBox1.SelectedItem as Productos;

                if (producto != null)
                {
                    txtcodigo2.Text = producto.Id.ToString();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(comboBox1.SelectedValue);

            using (var db = new MaquinaExpendedoraEntities())
            {
                var producto = db.Productos.FirstOrDefault(p => p.Id == id);

                if (producto != null)
                {
                    producto.Precio = Convert.ToDecimal(txtprecio.Text);
                    producto.Cantidad = Convert.ToInt32(txtcantida.Text);

                    db.SaveChanges();

                    MessageBox.Show("Producto actualizado correctamente");
                }
            }
        }

        private void flecha_Click(object sender, EventArgs e)
        {
            Form1 maquina = new Form1();
            maquina.Show();
            this.Close();
        }
    }
}

