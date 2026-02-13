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

namespace CarSalesApp
{
    public partial class BrandsForm : Form
    {
        int selectedId = 0; 

        public BrandsForm()
        {
            InitializeComponent();
            DisplayData(); 
        }

        private void DisplayData()
        {
            using (SqlConnection con = new SqlConnection(Form1.cs))
            {
                con.Open();
                SqlDataAdapter adapt = new SqlDataAdapter("SELECT * FROM Brands", con);
                DataTable dt = new DataTable();
                adapt.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void ClearData()
        {
            txtBrandName.Text = "";
            selectedId = 0;
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (txtBrandName.Text != "")
            {
                using (SqlConnection con = new SqlConnection(Form1.cs))
                {
                    try
                    {
                        SqlCommand cmd = new SqlCommand("INSERT INTO Brands(Brand_Name) VALUES(@name)", con);
                        con.Open();
                        cmd.Parameters.AddWithValue("@name", txtBrandName.Text.Trim()); 

                        cmd.ExecuteNonQuery(); 

                        MessageBox.Show("Марката е добавена успешно!");
                        DisplayData();
                        ClearData();
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2627 || ex.Number == 2601)
                        {
                            MessageBox.Show("Тази марка вече съществува в базата!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            MessageBox.Show("Възникна грешка: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Моля въведете име на марка!");
            }
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            if (selectedId != 0 && txtBrandName.Text != "")
            {
                using (SqlConnection con = new SqlConnection(Form1.cs))
                {
                    try
                    {
                        SqlCommand cmd = new SqlCommand("UPDATE Brands SET Brand_Name=@name WHERE Id=@id", con);
                        con.Open();

                        cmd.Parameters.AddWithValue("@id", selectedId);
                        cmd.Parameters.AddWithValue("@name", txtBrandName.Text.Trim());

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Записът е обновен!");
                        DisplayData();
                        ClearData();
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2627 || ex.Number == 2601)
                        {
                            MessageBox.Show("Тази марка вече съществува! Изберете друго име.",
                                            "Дублиране", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            MessageBox.Show("Възникна грешка: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Моля изберете запис за редакция!");
            }
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (selectedId != 0)
            {
                using (SqlConnection con = new SqlConnection(Form1.cs))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM Brands WHERE Id=@id", con);
                    con.Open();
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Изтрито!");
                    DisplayData();
                    ClearData();
                }
            }
        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            selectedId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());
            txtBrandName.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
        }

    }
}
