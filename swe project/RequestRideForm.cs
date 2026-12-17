using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.Shared;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;

namespace swe_project
{
    public partial class RequestRideForm : Form
    {
        CrystalReport1 CR;
        string ordb = "Data source=orcl;User Id=YOUR_USER;Password=YOUR_PASSWORD;";
        OracleConnection conn;
        public RequestRideForm()
        {
            InitializeComponent();
        }

        private void RequestRideForm_Load(object sender, EventArgs e)
        {

            conn = new OracleConnection(ordb);
            conn.Open();
            CR = new CrystalReport1();
            foreach (ParameterDiscreteValue v in CR.ParameterFields[1].DefaultValues)
                VehicleType.Items.Add(v.Value);



        }

        private void GenerateReport_Click(object sender, EventArgs e)
        {
            CR.SetParameterValue(0, textBox1.Text);
            CR.SetParameterValue(1, VehicleType.Text);
            CR.SetParameterValue(2, textBox2.Text);
            crystalReportViewer1.ReportSource = CR;


        }


        private void VehicleType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }


        private void crystalReportViewer1_Load_1(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void confirm_requesst_Click(object sender, EventArgs e)
        {
            
            OracleCommand c = new OracleCommand("select id from vehicles where driver_id = :id", conn);
            c.Parameters.Add("id", driver_id.Text.ToString());

            OracleDataReader d = c.ExecuteReader();
            
            if ( d.Read()) // if a row exists
            {
                int vehicleID = int.Parse( d[0].ToString());
                string status = "in_progress";                      

                OracleCommand insertCmd = new OracleCommand(@"insert into rides values (seq1.nextval,
                :id1, :id2,:vehicleID,:text1,:text2,:dist,:fares,:status,sysdate,:time)", conn);
                insertCmd.Parameters.Add("id1", textBox3.Text.ToString());
                insertCmd.Parameters.Add("id2", driver_id.Text.ToString()); // or another value
                insertCmd.Parameters.Add("vehicleID", vehicleID);
                insertCmd.Parameters.Add("text1", textBox1.Text.ToString());
                insertCmd.Parameters.Add("text2", textBox2.Text.ToString());
                insertCmd.Parameters.Add("dist", vehicleID);
                insertCmd.Parameters.Add("fares", vehicleID );
                insertCmd.Parameters.Add("status", status);
               insertCmd.Parameters.Add("dropTime", DateTime.Now.AddHours(1));

                int r = insertCmd.ExecuteNonQuery();

                if (r != -1)
                {
                    MessageBox.Show("Ride request is confirmed");
                }
            }
            else
            {
                MessageBox.Show("User not found.");
            }

            d.Close();
          
        }

        private void driver_id_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PaymentMethod_Enter(object sender, EventArgs e)
        {

        }
    }
}
