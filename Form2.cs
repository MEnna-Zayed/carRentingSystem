using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
namespace SW_project
{
    public partial class Form2 : Form
    {
        string ordb = "Data Source =ORCL;User Id =hr;Password=hr;";
        OracleConnection connection;
        public Form2()
        {
            InitializeComponent();       
            
            
           
            loadCarIDs();
        }
        private void car_form2(object sender, EventArgs e)
        {
            try
            {
                connection = new OracleConnection(ordb);
                connection.Open();

                OracleCommand cmd = new OracleCommand();
                cmd.Connection = connection;
                cmd.CommandText = "insert into CARS values (:CARID,:MODEL, :BRAND, :YEAR, :DAILYRATE, :STATUS)";
                cmd.Parameters.Add("CARID", carid.Text);
                cmd.Parameters.Add("MODEL", MODEL.Text);
                cmd.Parameters.Add("BRAND", TYPE.Text);
                cmd.Parameters.Add("YEAR", YEAR.Text);
                cmd.Parameters.Add("DAILYRATE", DAILYRATE.Text);
                cmd.Parameters.Add("STATUS", STATUS.Text);
                int r = cmd.ExecuteNonQuery();
                if (r != -1)
                {
                    MessageBox.Show("New Car is Added");
                }
                connection.Close();
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                OracleConnection connection = new OracleConnection(ordb);
                connection.Open();


                OracleCommand cmd = new OracleCommand();
                cmd.Connection = connection;
                cmd.CommandText = "SELECT * FROM CARS WHERE BRAND = :BRAND AND STATUS = :STATUS";

                cmd.Parameters.Add("BRAND", TYPE2.Text);
                cmd.Parameters.Add("STATUS", STATUS2.Text);

                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;

                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                OracleConnection connection = new OracleConnection(ordb);
                connection.Open();

                OracleCommand cmd = new OracleCommand();
                cmd.Connection = connection;

                cmd.CommandText = @"UPDATE CARS 
                            SET MODEL = :MODEL,
                                BRAND = :BRAND,
                                YEAR = :YEAR,
                                DAILYRATE = :DAILYRATE,
                                STATUS = :STATUS
                            WHERE CARID = :CARID";

                cmd.Parameters.Add("MODEL", MODEL3.Text);
                cmd.Parameters.Add("BRAND", TYPE3.Text);
                cmd.Parameters.Add("YEAR", YEAR3.Text);
                cmd.Parameters.Add("DAILYRATE", DAILYRENT3.Text);
                cmd.Parameters.Add("STATUS", STATUS3.Text);
                cmd.Parameters.Add("CARID", carid3.Text);

                int r = cmd.ExecuteNonQuery();

                if (r > 0)
                    MessageBox.Show("Car Updated Successfully");
                else
                    MessageBox.Show("No Car Found with this ID");

                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                OracleConnection connection = new OracleConnection(ordb);
                connection.Open();

                OracleCommand cmd = new OracleCommand();
                cmd.Connection = connection;

                cmd.CommandText = @"Delete from cars
                                  where CARID=:CARID"
                            ;

                cmd.Parameters.Add("CARID", IDcombo.Text);


                int r = cmd.ExecuteNonQuery();

                if (r > 0)
                {
                    MessageBox.Show("Car deleted Successfully");
                    IDcombo.Items.RemoveAt(IDcombo.SelectedIndex);
                }

                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        void loadCarIDs()
        {
            IDcombo.Items.Clear();

            OracleConnection conn = new OracleConnection(ordb);
            conn.Open();

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "SELECT CARID FROM CARS";

            OracleDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                IDcombo.Items.Add(dr[0].ToString());
            }

            dr.Close();
            conn.Close();
        }

        private void label17_Click(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void Form2_Load(object sender, EventArgs e)
        {

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void label5_Click(object sender, EventArgs e)
        {

        }
        private void STATUS_TextChanged(object sender, EventArgs e)
        {

        }
        private void MODEL3_TextChanged(object sender, EventArgs e)
        {

        }
       private void TYPE_TextChanged(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void STATUS3_TextChanged(object sender, EventArgs e)
        {

        }

        private void DAILYRENT3_TextChanged(object sender, EventArgs e)
        {

        }

        private void YEAR3_TextChanged(object sender, EventArgs e)
        {

        }

        private void TYPE3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ID_Click(object sender, EventArgs e)
        {

        }

        private void DAILYRATE_TextChanged(object sender, EventArgs e)
        {

        }

        private void YEAR_TextChanged(object sender, EventArgs e)
        {

        }

        private void IDcombo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void MODEL_TextChanged(object sender, EventArgs e)
        {

        }

        private void carid_TextChanged(object sender, EventArgs e)
        {

        }

        private void STATUS2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}