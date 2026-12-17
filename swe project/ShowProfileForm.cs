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
    public partial class ShowProfileForm : Form
    {
        string ordb = "Data source=orcl;User Id=YOUR_USER;Password=YOUR_PASSWORD;";
        OracleConnection conn;
        CrystalReport2 crystal;
        public ShowProfileForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ShowProfileForm_Load(object sender, EventArgs e)
        {

            conn = new OracleConnection(ordb);
            conn.Open();
            crystal = new CrystalReport2();
            comboBox1.Items.Add("1");
            comboBox1.Items.Add("2");
            comboBox1.Items.Add("3");
            comboBox1.Items.Add("4");
            comboBox1.Items.Add("5");

        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            crystal.SetParameterValue(0, textBox1.Text);
            crystalReportViewer1.ReportSource = crystal;

        }

        private void RideID_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "insert into reviews values (seq.nextval,:id,:id2,:rate,sysdate)";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add("id", RideID.Text.ToString());
            cmd.Parameters.Add("id2", textBox1.Text.ToString());
            cmd.Parameters.Add("rate", comboBox1.SelectedIndex.ToString());
            cmd.CommandType = CommandType.Text;
            int r = cmd.ExecuteNonQuery();
            if (r != -1)
            {
                MessageBox.Show("Review added successfully");
            }

        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
