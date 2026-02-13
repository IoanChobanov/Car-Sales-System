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
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();

            chartCommission.Visible = false;

            cmbReports.Items.Add("1. Коли с цена над 1000 лв.");
            cmbReports.Items.Add("2. Сведения (Рег. номер, Марка, ЕГН)");
            cmbReports.Items.Add("3. Сортиране по Марка и Дата на продажба");
            cmbReports.Items.Add("4. Търсене на собственик по ЕГН");
            cmbReports.Items.Add("5. Марки с 'М' произведени преди 1990");
            cmbReports.Items.Add("6. Непродадени коли преди 1990");
            cmbReports.Items.Add("7. Изчисление на комисионна (10%)");
            cmbReports.Items.Add("8. Списък на всички продажби");

            cmbReports.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(Form1.cs))
            {
                con.Open();
                string query = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                chartCommission.Visible = false;

                switch (cmbReports.SelectedIndex)
                {
                    case 0:
                        query = @"SELECT b.Brand_Name AS Марка, c.Registration_Number AS Номер, c.Price AS Цена 
                                  FROM Car c 
                                  JOIN Brands b ON c.Brand_ID = b.Id 
                                  WHERE c.Price > 1000";
                        break;

                    case 1:
                        query = @"SELECT c.Registration_Number AS Номер, b.Brand_Name AS Марка, o.EGN AS ЕГН, o.First_Name + ' ' + o.Last_Name AS Собственик
                                  FROM Car_Owner o
                                  JOIN Car c ON o.Car_ID = c.Id
                                  JOIN Brands b ON c.Brand_ID = b.Id";
                        break;

                    case 2:
                        query = @"SELECT b.Brand_Name AS Марка, s.Date_Of_Sale AS Дата, c.Registration_Number AS Номер
                                  FROM Car_Sale s 
                                  JOIN Car c ON s.Car_ID = c.Id 
                                  JOIN Brands b ON c.Brand_ID = b.Id 
                                  ORDER BY b.Brand_Name ASC, s.Date_Of_Sale ASC";
                        break;

                    case 3:
                        if (txtSearch.Text == "")
                        {
                            MessageBox.Show("Моля въведете ЕГН в полето за търсене!", "Внимание");
                            return;
                        }
                        query = @"SELECT o.First_Name, o.Last_Name, c.Registration_Number, b.Brand_Name
                                  FROM Car_Owner o 
                                  JOIN Car c ON o.Car_ID = c.Id 
                                  JOIN Brands b ON c.Brand_ID = b.Id 
                                  WHERE o.EGN = @egn";
                        cmd.Parameters.AddWithValue("@egn", txtSearch.Text.Trim());
                        break;

                    case 4:
                        query = @"SELECT b.Brand_Name, c.Manufacture_Year, c.Price 
                                  FROM Car c 
                                  JOIN Brands b ON c.Brand_ID = b.Id 
                                  WHERE (b.Brand_Name LIKE N'М%' OR b.Brand_Name LIKE 'M%') 
                                  AND c.Manufacture_Year < 1990";
                        break;

                    case 5:
                        query = @"SELECT c.Registration_Number, b.Brand_Name, c.Manufacture_Year
                                  FROM Car c 
                                  JOIN Brands b ON c.Brand_ID = b.Id
                                  LEFT JOIN Car_Sale s ON c.Id = s.Car_ID 
                                  WHERE c.Manufacture_Year < 1990 AND s.Id IS NULL";
                        break;

                    case 6:
                        query = @"SELECT 
                                    COUNT(*) AS [Общ брой продадени автомобили], 
                                    SUM(c.Commission) AS [Обща реализирана печалба (Лв.)]
                                  FROM Car_Sale s
                                  JOIN Car c ON s.Car_ID = c.Id";
                        break;

                    case 7:
                        query = @"SELECT 
                                    o.First_Name + ' ' + o.Last_Name AS [Име и Фамилия], 
                                    b.Brand_Name AS Марка, 
                                    c.Manufacture_Year AS [Година], 
                                    c.Price AS [Печалба преди комисионна],
                                    c.Price - c.Commission AS [Печалба на клиента след комсионна]
                                  FROM Car_Sale s
                                  JOIN Car c ON s.Car_ID = c.Id
                                  JOIN Brands b ON c.Brand_ID = b.Id
                                  JOIN Car_Owner o ON s.Owner_ID = o.Id
                                  ORDER BY o.EGN";

                        cmd.CommandText = query;
                        SqlDataAdapter daList = new SqlDataAdapter(cmd);
                        DataTable dtList = new DataTable();
                        daList.Fill(dtList);
                        dataGridView1.DataSource = dtList;

                        string chartSql = @"SELECT 
                                                o.First_Name AS Име, 
                                                SUM(c.Commission) AS ОбщаПечалба
                                            FROM Car_Sale s
                                            JOIN Car c ON s.Car_ID = c.Id
                                            JOIN Car_Owner o ON s.Owner_ID = o.Id
                                            GROUP BY o.First_Name, o.Last_Name"; 

                        SqlDataAdapter daChart = new SqlDataAdapter(chartSql, con);
                        DataTable dtChart = new DataTable();
                        daChart.Fill(dtChart);

                        double grandTotal = 0;
                        foreach (DataRow row in dtChart.Rows)
                        {
                            if (row["ОбщаПечалба"] != DBNull.Value)
                            {
                                grandTotal += Convert.ToDouble(row["ОбщаПечалба"]);
                            }
                        }

                        chartCommission.Visible = true; 
                        chartCommission.Titles.Clear();
                        chartCommission.Titles.Add($"Приход по Клиенти\nОБЩА ПЕЧАЛБА НА ФИРМАТА: {grandTotal:F2} лв.");

                        chartCommission.DataSource = dtChart;
                        chartCommission.Series.Clear(); 
                        chartCommission.Series.Add("Печалба (Лв.)");

                        chartCommission.Series["Печалба (Лв.)"].XValueMember = "Име";
                        chartCommission.Series["Печалба (Лв.)"].YValueMembers = "ОбщаПечалба";
                        chartCommission.Series["Печалба (Лв.)"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
                        chartCommission.Series["Печалба (Лв.)"].IsValueShownAsLabel = true; 
                        chartCommission.DataBind(); 

                        query = "";
                        break;
                }

                if (query != "")
                {
                    cmd.CommandText = query;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Няма намерени резултати за тази справка.");
                    }
                }
            }
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {

        }
    }
}
