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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            Passenger.Click += (s, e) => ShowChild(new PassengerForm());
            Driver.Click += (s, e) => ShowChild(new viewPastRides());
            Admin.Click += (s, e) => ShowChild(new AdminForm());
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
        private void ShowChild(Form child)
        {
            // 1) Hide this nav form so it’s not in the way
            this.Hide();

            // 2) When the child closes, re‑show nav:
            child.FormClosed += (s, e) => this.Show();

            // 3) Show the child non‑modally (or you can call ShowDialog())
            child.Show();
        }

        private void Admin_Click(object sender, EventArgs e)
        {

        }

        private void Passenger_Click(object sender, EventArgs e)
        {

        }

        private void Driver_Click(object sender, EventArgs e)
        {

        }
    }
}
