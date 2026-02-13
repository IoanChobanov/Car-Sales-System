using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarSalesApp
{
    public partial class CarsForm : Form
    {
        int selectedId = 0;

        public CarsForm()
        {
            InitializeComponent();
            LoadBrands();
            DisplayData();
        }

        private void LoadBrands()
        {
            using (SqlConnection con = new SqlConnection(Form1.cs))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Brand_Name FROM Brands", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbBrand.DataSource = dt;
                cmbBrand.DisplayMember = "Brand_Name";
                cmbBrand.ValueMember = "Id";
                cmbBrand.SelectedIndex = -1;
            }
        }

        private void DisplayData()
        {
            using (SqlConnection con = new SqlConnection(Form1.cs))
            {
                con.Open();
                string sql = @"SELECT c.Id, c.Registration_Number, b.Brand_Name, c.Manufacture_Year, c.Price 
                               FROM Car c 
                               JOIN Brands b ON c.Brand_ID = b.Id";
                SqlDataAdapter adapt = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                adapt.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void ClearData()
        {
            txtReg.Text = "";
            txtYear.Text = "";
            txtPrice.Text = "";
            cmbBrand.SelectedIndex = -1;
            selectedId = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtReg.Text != "" && txtYear.Text != "" && txtPrice.Text != "" && cmbBrand.SelectedIndex != -1)
            {
                string regInput = NormalizeLicensePlate(txtReg.Text);
                string pattern = @"^[АВЕКМНОРСТУХ]{1,2}[0-9]{4}[АВЕКМНОРСТУХ]{2}$";

                if (!Regex.IsMatch(regInput, pattern))
                {
                    MessageBox.Show("Грешен номер! Ползвайте само: А, В, Е, К, М, Н, О, Р, С, Т, У, Х.", "Грешка");
                    return;
                }

                using (SqlConnection con = new SqlConnection(Form1.cs))
                {
                    try
                    {
                        float price = float.Parse(txtPrice.Text);
                        float commission = price * 0.10f;

                        string sql = "INSERT INTO Car(Registration_Number, Brand_ID, Manufacture_Year, Price, Commission) VALUES(@reg, @brandId, @year, @price, @comm)";

                        SqlCommand cmd = new SqlCommand(sql, con);
                        con.Open();
                        cmd.Parameters.AddWithValue("@reg", regInput);
                        cmd.Parameters.AddWithValue("@brandId", cmbBrand.SelectedValue);
                        cmd.Parameters.AddWithValue("@year", int.Parse(txtYear.Text));
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@comm", commission); 

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Колата е добавена!");
                        DisplayData();
                        ClearData();
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2627 || ex.Number == 2601) MessageBox.Show("Този номер вече съществува!");
                        else MessageBox.Show("Грешка: " + ex.Message);
                    }
                }
            }
            else { MessageBox.Show("Попълнете всички полета!"); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId != 0)
            {
                string regInput = NormalizeLicensePlate(txtReg.Text);
                string pattern = @"^[АВЕКМНОРСТУХ]{1,2}[0-9]{4}[АВЕКМНОРСТУХ]{2}$";

                if (!Regex.IsMatch(regInput, pattern))
                {
                    MessageBox.Show("Грешен номер!", "Грешка");
                    return;
                }

                using (SqlConnection con = new SqlConnection(Form1.cs))
                {
                    try
                    {
                        float price = float.Parse(txtPrice.Text);
                        float commission = price * 0.10f;

                        string sql = "UPDATE Car SET Registration_Number=@reg, Brand_ID=@brandId, Manufacture_Year=@year, Price=@price, Commission=@comm WHERE Id=@id";

                        SqlCommand cmd = new SqlCommand(sql, con);
                        con.Open();
                        cmd.Parameters.AddWithValue("@id", selectedId);
                        cmd.Parameters.AddWithValue("@reg", regInput);
                        cmd.Parameters.AddWithValue("@brandId", cmbBrand.SelectedValue);
                        cmd.Parameters.AddWithValue("@year", int.Parse(txtYear.Text));
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@comm", commission); 

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Обновено!");
                        DisplayData();
                        ClearData();
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2627 || ex.Number == 2601) MessageBox.Show("Този номер вече е зает!");
                        else MessageBox.Show("Грешка: " + ex.Message);
                    }
                }
            }
            else { MessageBox.Show("Изберете кола!"); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId != 0)
            {
                if (MessageBox.Show("Сигурни ли сте?", "Потвърждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection(Form1.cs))
                    {
                        SqlCommand cmd = new SqlCommand("DELETE FROM Car WHERE Id=@id", con);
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());
            txtReg.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            cmbBrand.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtYear.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            txtPrice.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
        }

        private string NormalizeLicensePlate(string input)
        {
            string plate = input.ToUpper().Trim();

            plate = plate.Replace('A', 'А')
                         .Replace('B', 'В')
                         .Replace('E', 'Е')
                         .Replace('K', 'К')
                         .Replace('M', 'М')
                         .Replace('H', 'Н') 
                         .Replace('O', 'О')
                         .Replace('P', 'Р') 
                         .Replace('C', 'С') 
                         .Replace('T', 'Т')
                         .Replace('Y', 'У') 
                         .Replace('X', 'Х'); 

            return plate;
        }
    }
}
