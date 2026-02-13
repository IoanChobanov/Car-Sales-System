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
    public partial class CarSalesForm : Form
    {
        int selectedId = 0;

        public CarSalesForm()
        {
            InitializeComponent();
            LoadCombos();
            DisplayData();
        }

        private void LoadCombos()
        {
            using (SqlConnection con = new SqlConnection(Form1.cs))
            {
                con.Open();

                SqlDataAdapter daCar = new SqlDataAdapter("SELECT Id, Registration_Number FROM Car", con);
                DataTable dtCar = new DataTable();
                daCar.Fill(dtCar);
                cmbCar.DataSource = dtCar;
                cmbCar.DisplayMember = "Registration_Number";
                cmbCar.ValueMember = "Id";
                cmbCar.SelectedIndex = -1;

                string ownerSql = "SELECT Id, First_Name + ' ' + Last_Name AS FullName FROM Car_Owner";
                SqlDataAdapter daOwner = new SqlDataAdapter(ownerSql, con);
                DataTable dtOwner = new DataTable();
                daOwner.Fill(dtOwner);
                cmbOwner.DataSource = dtOwner;
                cmbOwner.DisplayMember = "FullName";
                cmbOwner.ValueMember = "Id";
                cmbOwner.SelectedIndex = -1;
            }
        }

        private void DisplayData()
        {
            using (SqlConnection con = new SqlConnection(Form1.cs))
            {
                con.Open();
                string sql = @"SELECT s.Id, s.Date_Of_Sale, c.Registration_Number, o.First_Name, o.Last_Name 
                               FROM Car_Sale s 
                               JOIN Car c ON s.Car_ID = c.Id
                               JOIN Car_Owner o ON s.Owner_ID = o.Id";

                SqlDataAdapter adapt = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                adapt.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void ClearData()
        {
            cmbCar.SelectedIndex = -1;
            cmbOwner.SelectedIndex = -1;
            dtpDate.Value = DateTime.Now;
            selectedId = 0;
        }

        private bool IsOwnerBuyingOwnCar(int carId, int ownerRowId)
        {
            using (SqlConnection con = new SqlConnection(Form1.cs))
            {
                con.Open();
                string sql = "SELECT COUNT(*) FROM Car_Owner WHERE Id = @ownerId AND Car_ID = @carId";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@ownerId", ownerRowId);
                cmd.Parameters.AddWithValue("@carId", carId);

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        private bool SaleExists(int carId, int ownerId, int excludeId = 0)
        {
            using (SqlConnection con = new SqlConnection(Form1.cs))
            {
                con.Open();
                string sql = "SELECT COUNT(*) FROM Car_Sale WHERE Car_ID = @carId AND Owner_ID = @ownerId AND Id != @excludeId";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@carId", carId);
                cmd.Parameters.AddWithValue("@ownerId", ownerId);
                cmd.Parameters.AddWithValue("@excludeId", excludeId);

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbCar.SelectedIndex != -1 && cmbOwner.SelectedIndex != -1)
            {
                int selectedCarId = (int)cmbCar.SelectedValue;
                int selectedOwnerId = (int)cmbOwner.SelectedValue;

                if (IsOwnerBuyingOwnCar(selectedCarId, selectedOwnerId))
                {
                    MessageBox.Show("Грешка: Собственикът не може да закупи собствената си кола!",
                                    "Невалидна операция", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (SaleExists(selectedCarId, selectedOwnerId, 0))
                {
                    MessageBox.Show("Тази продажба вече е въведена в системата!",
                                    "Дублиране", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection con = new SqlConnection(Form1.cs))
                {
                    try
                    {
                        string sql = "INSERT INTO Car_Sale(Date_Of_Sale, Car_ID, Owner_ID) VALUES(@date, @carId, @ownerId)";
                        SqlCommand cmd = new SqlCommand(sql, con);
                        con.Open();

                        cmd.Parameters.AddWithValue("@date", dtpDate.Value);
                        cmd.Parameters.AddWithValue("@carId", selectedCarId);
                        cmd.Parameters.AddWithValue("@ownerId", selectedOwnerId);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Продажбата е записана успешно!");
                        DisplayData();
                        ClearData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Грешка: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Моля изберете Кола и Купувач!");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId != 0)
            {
                int selectedCarId = (int)cmbCar.SelectedValue;
                int selectedOwnerId = (int)cmbOwner.SelectedValue;

                if (IsOwnerBuyingOwnCar(selectedCarId, selectedOwnerId))
                {
                    MessageBox.Show("Грешка: Собственикът не може да закупи собствената си кола!",
                                    "Невалидна операция", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (SaleExists(selectedCarId, selectedOwnerId, selectedId))
                {
                    MessageBox.Show("Тази комбинация от Кола и Купувач вече съществува в друг запис!",
                                    "Дублиране", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection con = new SqlConnection(Form1.cs))
                {
                    try
                    {
                        string sql = "UPDATE Car_Sale SET Date_Of_Sale=@date, Car_ID=@carId, Owner_ID=@ownerId WHERE Id=@id";
                        SqlCommand cmd = new SqlCommand(sql, con);
                        con.Open();

                        cmd.Parameters.AddWithValue("@id", selectedId);
                        cmd.Parameters.AddWithValue("@date", dtpDate.Value);
                        cmd.Parameters.AddWithValue("@carId", selectedCarId);
                        cmd.Parameters.AddWithValue("@ownerId", selectedOwnerId);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Продажбата е обновена!");
                        DisplayData();
                        ClearData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Грешка: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Изберете продажба за редакция!");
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
                        SqlCommand cmd = new SqlCommand("DELETE FROM Car_Sale WHERE Id=@id", con);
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
            dtpDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[1].Value);

            cmbCar.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();

            string firstName = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            string lastName = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            cmbOwner.Text = firstName + " " + lastName;
        }
    }
}
