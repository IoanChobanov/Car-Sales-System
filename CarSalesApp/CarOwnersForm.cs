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
using System.Text.RegularExpressions;

namespace CarSalesApp
{
    public partial class CarOwnersForm : Form
    {
        int selectedId = 0;

        public CarOwnersForm()
        {
            InitializeComponent();
            LoadCars();
            DisplayData();
        }

        private void LoadCars()
        {
            using (SqlConnection con = new SqlConnection(Form1.cs))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Registration_Number FROM Car", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbCar.DataSource = dt;
                cmbCar.DisplayMember = "Registration_Number";
                cmbCar.ValueMember = "Id";
                cmbCar.SelectedIndex = -1;
            }
        }

        private void DisplayData()
        {
            using (SqlConnection con = new SqlConnection(Form1.cs))
            {
                con.Open();
                string sql = @"SELECT o.Id, c.Registration_Number, o.EGN, o.First_Name, o.Last_Name 
                               FROM Car_Owner o 
                               JOIN Car c ON o.Car_ID = c.Id";
                SqlDataAdapter adapt = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                adapt.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void ClearData()
        {
            txtEGN.Text = ""; txtFirstName.Text = ""; txtLastName.Text = "";
            cmbCar.SelectedIndex = -1; selectedId = 0;
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtEGN.Text == "" || txtFirstName.Text == "" || txtLastName.Text == "" || cmbCar.SelectedIndex == -1)
            {
                MessageBox.Show("Попълнете всички полета!");
                return;
            }

            
            if (!Regex.IsMatch(txtEGN.Text, @"^[0-9]{10}$"))
            {
                MessageBox.Show("ЕГН трябва да съдържа точно 10 цифри!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }
 
            using (SqlConnection con = new SqlConnection(Form1.cs))
            {
                try
                {
                    string sql = "INSERT INTO Car_Owner(Car_ID, EGN, First_Name, Last_Name) VALUES(@carId, @egn, @first, @last)";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    con.Open();
                    cmd.Parameters.AddWithValue("@carId", cmbCar.SelectedValue);
                    cmd.Parameters.AddWithValue("@egn", txtEGN.Text);
                    cmd.Parameters.AddWithValue("@first", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("@last", txtLastName.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Собственикът е добавен!");
                    DisplayData();
                    ClearData();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                        MessageBox.Show("Това ЕГН вече съществува!", "Дубликат", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else
                        MessageBox.Show("Грешка: " + ex.Message);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Изберете запис за редакция!");
                return;
            }

            if (!Regex.IsMatch(txtEGN.Text, @"^[0-9]{10}$"))
            {
                MessageBox.Show("ЕГН трябва да е точно 10 цифри!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection con = new SqlConnection(Form1.cs))
            {
                try
                {
                    string sql = "UPDATE Car_Owner SET Car_ID=@carId, EGN=@egn, First_Name=@first, Last_Name=@last WHERE Id=@id";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    con.Open();
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    cmd.Parameters.AddWithValue("@carId", cmbCar.SelectedValue);
                    cmd.Parameters.AddWithValue("@egn", txtEGN.Text);
                    cmd.Parameters.AddWithValue("@first", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("@last", txtLastName.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Обновено!");
                    DisplayData();
                    ClearData();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                        MessageBox.Show("Това ЕГН вече съществува!", "Дубликат", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else
                        MessageBox.Show("Грешка: " + ex.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId != 0)
            {
                if (MessageBox.Show("Сигурни ли сте?", "Потвърждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection(Form1.cs))
                    {
                        SqlCommand cmd = new SqlCommand("DELETE FROM Car_Owner WHERE Id=@id", con);
                        con.Open();
                        cmd.Parameters.AddWithValue("@id", selectedId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Изтрито!");
                        DisplayData();
                        ClearData();
                    }
                }
            }
        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            selectedId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());
            cmbCar.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtEGN.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtFirstName.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            txtLastName.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
        }
    }
}

