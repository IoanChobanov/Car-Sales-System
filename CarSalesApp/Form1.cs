using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarSalesApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public static string cs = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BrandsForm form = new BrandsForm();
            form.Show();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CarsForm form = new CarsForm();
            form.Show();
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            CarOwnersForm form = new CarOwnersForm();
            form.Show();
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            CarSalesForm form = new CarSalesForm();
            form.Show();
  
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ReportsForm form = new ReportsForm();
            form.Show();
        }
    }
}
