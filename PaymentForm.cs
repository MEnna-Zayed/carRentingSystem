using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace SW_project
{
    public partial class PaymentForm : Form
    {
        double totalCost;
        int bookingID;
        string ordb = "Data Source = ORCL; User Id = hr; Password=hr";
        OracleConnection conn;
        public PaymentForm(int bookingid, double cost)
        {
            InitializeComponent();
            totalCost = cost;
            bookingID = bookingid;
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            conn = new OracleConnection(ordb);
            conn.Open();
            label3.Text = "Total Cost = " + totalCost + " EGP";
            label3.Left = (this.ClientSize.Width - label3.Width) / 2;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtCard.Text))
            {
                MessageBox.Show(
                    "Please enter Card Name and Card Number.",
                    "Missing Payment Info",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            OracleCommand cmd = new OracleCommand("ProcessPayment", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("p_booking_id", bookingID);
            cmd.Parameters.Add("p_name", txtName.Text);
            cmd.Parameters.Add("p_card", txtCard.Text);
            cmd.Parameters.Add("p_amount", totalCost);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Payment Successful ✔");
            this.Close();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void PaymentForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            conn.Dispose();
        }
    }
}