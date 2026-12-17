using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace swe_project
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
            
            EditVehicles.Click += (s, e) => ShowChild(new AdminEditVehicles());
            RideFare.Click += (s, e) => ShowChild(new RideFare());
            PaymentStatusDetails.Click += (s, e) => ShowChild(new PaymentStatusDetails());
        }

        private void ViewRides_Click(object sender, EventArgs e)
        {

        }

        private void AdminForm_Load(object sender, EventArgs e)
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
    }
}
