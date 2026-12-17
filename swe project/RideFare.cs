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
    public partial class RideFare : Form
    {
        
        public RideFare()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void ViewRides_Click(object sender, EventArgs e) // admin can view past rides fees 
        {
            string connStr = "Data Source=orcl;User Id=YOUR_USER;Password=YOUR_PASSWORD;";
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();

                OracleCommand cmd = new OracleCommand("get_payment_info", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_id", OracleDbType.Int32).Value = Convert.ToInt32(textBox1.Text);
                cmd.Parameters.Add("p_amount", OracleDbType.Decimal).Direction = ParameterDirection.Output;
               

                cmd.ExecuteNonQuery();

                textBox2.Text = cmd.Parameters["p_amount"].Value.ToString();
               
            }
        
        
    }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
