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
    public partial class PaymentStatusDetails : Form
    {
        string ordb = "Data source=orcl;User Id=YOUR_USER;Password=YOUR_PASSWORD;";
        OracleConnection conn;
        public PaymentStatusDetails()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)//admin can view payments_by_status
        {
            conn = new OracleConnection(ordb);
            conn.Open();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "get_payments_by_status";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("p_status", textBox1.Text);
            cmd.Parameters.Add("p_result", OracleDbType.RefCursor, ParameterDirection.Output);

            OracleDataReader dr = cmd.ExecuteReader();
            comboBox1.Items.Clear();
            while (dr.Read())
            {
                comboBox1.Items.Add(dr[0]); 
            }
            dr.Close();
        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
