using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;


namespace SW_project
{


    public partial class Form1: Form
    {
        string ordb = "Data Source = ORCL; User Id = hr; Password=hr";
        OracleConnection conn ;
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Font = new Font("Segoe UI", 9.5f);
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 245);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9f);
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 252);
            dataGridView1.EnableHeadersVisualStyles = false;
            button1.BackColor = Color.FromArgb(24, 95, 165);
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            button2.BackColor = Color.FromArgb(24, 95, 165);
            button2.ForeColor = Color.White;
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;
            button2.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            conn = new OracleConnection(ordb);
            conn.Open();
            comboBox1.Items.Add("Show All");
            comboBox2.Items.Add("Show All");

            OracleCommand cmd1 = new OracleCommand();
            cmd1.Connection = conn;
            cmd1.CommandText = "SELECT DISTINCT Brand FROM Cars";
            cmd1.CommandType = CommandType.Text;

            OracleDataReader dr = cmd1.ExecuteReader();
            while (dr.Read())
            {
                comboBox1.Items.Add(dr[0]);
            }
            dr.Close();
            OracleCommand cmd2 = new OracleCommand();
            cmd2.Connection = conn;
            cmd2.CommandText = "SELECT Model FROM Cars";
            cmd2.CommandType = CommandType.Text;

            OracleDataReader dr2 = cmd2.ExecuteReader();
            while (dr2.Read())
            {
                comboBox2.Items.Add(dr2[0]);
            }
            dr2.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null) return;
            string selectedBrand = comboBox1.SelectedItem.ToString();
            comboBox2.Items.Clear();

            OracleCommand c = new OracleCommand();
            c.Connection = conn;

            if (selectedBrand == "Show All")
            {
                c.CommandText = "SELECT Model FROM Cars";
            }
            else
            {
                c.CommandText = "SELECT Model FROM Cars WHERE Brand=:brand";
                c.Parameters.Add("brand", selectedBrand);

            }
            comboBox2.Items.Add("Show All");

            c.CommandType = CommandType.Text;
            OracleDataReader dr = c.ExecuteReader();
            while (dr.Read())
            {
                comboBox2.Items.Add(dr[0]);
            }
            dr.Close();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime from = datefrom.Value.Date;
            DateTime to = dateto.Value.Date;
            DateTime today = DateTime.Today;

            if (from < today || to < today)
            {
                MessageBox.Show(
                    "You cannot select past dates. Please choose today or a future date.",
                    "Invalid Date",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (to < from)
            {
                MessageBox.Show(
                    "Return date must be after pickup date.",
                    "Invalid Date Range",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            string brand, model;
            if (comboBox1.SelectedItem == null || comboBox2.SelectedItem == null) brand = model = "Show All";
            else
            {
                brand = comboBox1.SelectedItem.ToString();
                model = comboBox2.SelectedItem.ToString();
            }
            
            OracleCommand cmd = new OracleCommand("SearchCarsFiltered", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("p_brand", brand);
            cmd.Parameters.Add("p_model", model);
            cmd.Parameters.Add("p_pickup", datefrom.Value);
            cmd.Parameters.Add("p_return", dateto.Value);
            cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleDataReader dr = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(dr);
            dataGridView1.DataSource = dt;

            dr.Close();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            int carId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CarID"].Value);
            double dailyRate = Convert.ToDouble(dataGridView1.CurrentRow.Cells["DailyRate"].Value);
            string brand = Convert.ToString(dataGridView1.CurrentRow.Cells["Brand"].Value);

            string model = Convert.ToString(dataGridView1.CurrentRow.Cells["Model"].Value);

            DateTime pickup = datefrom.Value;
            DateTime ret = dateto.Value;
            OracleCommand c = new OracleCommand("CalculateRentalCost", conn);
            c.CommandType = CommandType.StoredProcedure;
            c.Parameters.Add("p_car_id", carId);
            c.Parameters.Add("p_pickup", pickup);
            c.Parameters.Add("p_return", ret);
            c.Parameters.Add("p_total", OracleDbType.Int32).Direction = ParameterDirection.Output;
            c.ExecuteNonQuery();
            double total = ((Oracle.DataAccess.Types.OracleDecimal)
                 c.Parameters["p_total"].Value).ToDouble();

            BookingConfirmationForm f =
            new BookingConfirmationForm(carId, brand,model, total, pickup, ret);

            f.ShowDialog();
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            conn.Dispose();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
        private void datefrom_ValueChanged(object sender, EventArgs e)
        {
        }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}