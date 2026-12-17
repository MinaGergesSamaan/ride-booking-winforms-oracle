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

namespace swe_project
{
    public partial class PassengerForm : Form
    {
        public PassengerForm()
        {
            InitializeComponent();
            View_Profile.Click += (s, e) => ShowChild(new ShowProfileForm());
            RequestRide.Click += (s, e) => ShowChild(new RequestRideForm());
            CancelRide.Click += (s, e) => ShowChild(new CancelRideForm());
          
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        
        

        private void CancelRide_Click(object sender, EventArgs e)
        {
            
        }

        private void RequestRide_Click(object sender, EventArgs e)
        {
           
        }

        private void View_Profile_Click(object sender, EventArgs e)
        {
            
        }
        private void ShowChild(Form child)
        {
          
            this.Hide();         
            child.FormClosed += (s, e) => this.Show();         
            child.Show();
        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
