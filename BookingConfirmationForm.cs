using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace SW_project
{
    public partial class BookingConfirmationForm : Form
    {
        string ordb = "Data Source=orcl;User Id=hr;Password=hr;";
        OracleConnection conn;

        int carId;
        string carbrand;
        string carmodel;
        double totalCost;
        DateTime pickupDate;
        DateTime returnDate;
        public BookingConfirmationForm(int cId,string brand, string model, double cost, DateTime pickup, DateTime ret)
        {
            InitializeComponent();
            carId = cId;
            carbrand = brand;
            carmodel = model;
            totalCost = cost;
            pickupDate = pickup;
            returnDate = ret;
        }

        private void BookingConfirmationForm_Load(object sender, EventArgs e)
        {

            conn = new OracleConnection(ordb);
            conn.Open();
            


            labelCar.Text = "Car Model: " + carbrand + " "+carmodel;
            labelTotal.Text = "Total Cost: " + totalCost + " EGP";
            labelDates.Text = "From: " + pickupDate.ToShortDateString()
                            + " To: " + returnDate.ToShortDateString();
            labelCar.Left = (this.ClientSize.Width - labelCar.Width) / 2;
            labelTotal.Left = (this.ClientSize.Width - labelTotal.Width) / 2;
            labelDates.Left = (this.ClientSize.Width - labelDates.Width) / 2;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text) ||
                string.IsNullOrWhiteSpace(textBoxEmail.Text) ||
                string.IsNullOrWhiteSpace(textBoxPhone.Text))
            {
                MessageBox.Show(
                    "Please enter Name, Email, and Phone Number.",
                    "Missing Data",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            //insert customer
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"
                INSERT INTO Customers
                VALUES
                (
                    seq_customers.NEXTVAL,
                    :name,
                    :email,
                    :phone
                )";
            cmd.Parameters.Add("name", textBoxName.Text);
            cmd.Parameters.Add("email", textBoxEmail.Text);
            cmd.Parameters.Add("phone", textBoxPhone.Text);
            cmd.ExecuteNonQuery();


            OracleCommand getCustomerId = new OracleCommand();
            getCustomerId.Connection = conn;
            getCustomerId.CommandType = CommandType.StoredProcedure;
            getCustomerId.CommandText = "GetLastCustomerId";
            getCustomerId.Parameters.Add("p_id", OracleDbType.Int32).Direction =
                ParameterDirection.Output;

            getCustomerId.ExecuteNonQuery();

            int customerId =
                Convert.ToInt32(getCustomerId.Parameters["p_id"].Value.ToString());

            //insert booking
            OracleCommand bookCmd = new OracleCommand();
            bookCmd.Connection = conn;
            bookCmd.CommandType = CommandType.Text;
            bookCmd.CommandText = @"
                INSERT INTO Bookings
                VALUES
                (
                    seq_bookings.NEXTVAL,
                    :cust_id,
                    :car_id,
                    :pickup,
                    :ret,
                    :total,
                    'Pending'
                )";
            bookCmd.Parameters.Add("cust_id", customerId);
            bookCmd.Parameters.Add("car_id", carId);
            bookCmd.Parameters.Add("pickup", pickupDate);
            bookCmd.Parameters.Add("ret", returnDate);
            bookCmd.Parameters.Add("total", totalCost);

            bookCmd.ExecuteNonQuery();
            OracleCommand getBookingId = new OracleCommand();
            getBookingId.Connection = conn;
            getBookingId.CommandText =
                "SELECT seq_bookings.CURRVAL FROM dual";

            int bookingId =
                Convert.ToInt32(getBookingId.ExecuteScalar().ToString());
            PaymentForm f = new PaymentForm(bookingId, totalCost);
            this.Hide();

            f.ShowDialog();
        }

        private void BookingConfirmationForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            conn.Dispose();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}