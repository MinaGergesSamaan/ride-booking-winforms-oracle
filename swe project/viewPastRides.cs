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
    public partial class viewPastRides : Form
    {
        public viewPastRides()
        {
            InitializeComponent();
        }

        private void viewPastRides_Load(object sender, EventArgs e)
        {
          
        }

        private void button1_Click(object sender, EventArgs e)
        {

            string constr = "Data source=orcl;User Id=YOUR_USER;Password=YOUR_PASSWORD;";
            string cmdstr =  @"select  u.first_name, rd.pickup_loc, rd.dropoff_loc, rd.distance, rd.start_time, rd.end_time,rd.fare, rd.vehicle_id, rd.status
                        from rides rd,users u
                        where rd.driver_id= u.id and u.id=:id1";
            OracleDataAdapter adapter = new OracleDataAdapter(cmdstr, constr);
            adapter.SelectCommand.Parameters.Add("id1", textBox1.Text);
            DataSet ds = new DataSet();
            adapter.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0]; 
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
