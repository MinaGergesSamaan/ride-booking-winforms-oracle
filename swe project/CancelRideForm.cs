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

namespace swe_project
{
    public partial class CancelRideForm : Form
    {
        string ordb = "Data source=orcl;User Id=YOUR_USER;Password=YOUR_PASSWORD;";
        OracleConnection conn;
        public CancelRideForm()
        {
           
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            conn = new OracleConnection(ordb);
            conn.Open();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            string s = "in_progress";
            cmd.CommandText = "delete from rides where id=:id1 and status=:state";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add("id1", textBox1.Text);
            cmd.Parameters.Add("state", s);
            cmd.CommandType = CommandType.Text;
            int r = cmd.ExecuteNonQuery();
            if (r != -1)
            {
                MessageBox.Show("Ride deleted successfully");
            }
        }

        private void CancelRideForm_Load(object sender, EventArgs e)
        {

        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
