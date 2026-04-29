using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.DataAccess.Types;
using Oracle.DataAccess.Client;

namespace SW_project
{
    public partial class DialyReturnsForm : Form
    {
        public DialyReturnsForm()
        {
            InitializeComponent();
        }

        OracleDataAdapter adapter;
        DataSet ds = new DataSet();

       
        //show Returns
        private void button1_Click(object sender, EventArgs e)
        {
            string constr = "Data Source=orcl; User Id=hr; Password=hr;";

            string cmdstr = "";

            cmdstr = @"
        select BookingID, CarID, CustomerID, ReturnDate, Availability
        from Bookings
        where trunc(ReturnDate) = :selected_date";

            OracleConnection con = new OracleConnection(constr);

            adapter = new OracleDataAdapter(cmdstr, con);

            adapter.SelectCommand.Parameters.Add(
                "selected_date",
                OracleDbType.Date
            ).Value = dateTimePicker1.Value.Date;

            ds = new DataSet();

            adapter.Fill(ds, "Returns");

            dataGridView1.DataSource = ds.Tables["Returns"];

        }
        //Mark As Returned button
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a row first");
                return;
            }

            OracleCommandBuilder builder = new OracleCommandBuilder(adapter);

            int bookingId = Convert.ToInt32(
                dataGridView1.SelectedRows[0].Cells["BookingID"].Value
            );

            DataRow[] rows = ds.Tables["Returns"].Select("BookingID = " + bookingId);

            if (rows.Length > 0)
            {
                rows[0]["Availability"] = "Returned";
            }

            adapter.Update(ds, "Returns");

            MessageBox.Show("Marked as Returned ");
        }

       

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void DialyReturnsForm_Load(object sender, EventArgs e)
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
        }
    }
}
