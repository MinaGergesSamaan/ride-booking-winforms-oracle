
namespace swe_project
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.uber = new System.Windows.Forms.Label();
            this.Passenger = new System.Windows.Forms.Button();
            this.Driver = new System.Windows.Forms.Button();
            this.Admin = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // uber
            // 
            this.uber.AutoSize = true;
            this.uber.Font = new System.Drawing.Font("Arial Black", 40F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uber.Location = new System.Drawing.Point(489, 9);
            this.uber.Name = "uber";
            this.uber.Size = new System.Drawing.Size(257, 113);
            this.uber.TabIndex = 0;
            this.uber.Text = "Uber";
            this.uber.Click += new System.EventHandler(this.label1_Click);
            // 
            // Passenger
            // 
            this.Passenger.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Passenger.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Passenger.Location = new System.Drawing.Point(28, 380);
            this.Passenger.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Passenger.Name = "Passenger";
            this.Passenger.Size = new System.Drawing.Size(285, 91);
            this.Passenger.TabIndex = 1;
            this.Passenger.Text = "Passenger";
            this.Passenger.UseVisualStyleBackColor = false;
            this.Passenger.Click += new System.EventHandler(this.Passenger_Click);
            // 
            // Driver
            // 
            this.Driver.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Driver.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.Driver.Location = new System.Drawing.Point(470, 379);
            this.Driver.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Driver.Name = "Driver";
            this.Driver.Size = new System.Drawing.Size(285, 92);
            this.Driver.TabIndex = 2;
            this.Driver.Text = "Driver";
            this.Driver.UseVisualStyleBackColor = false;
            this.Driver.Click += new System.EventHandler(this.Driver_Click);
            // 
            // Admin
            // 
            this.Admin.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Admin.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.Admin.Location = new System.Drawing.Point(919, 379);
            this.Admin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Admin.Name = "Admin";
            this.Admin.Size = new System.Drawing.Size(285, 91);
            this.Admin.TabIndex = 3;
            this.Admin.Text = "Admin";
            this.Admin.UseVisualStyleBackColor = false;
            this.Admin.Click += new System.EventHandler(this.Admin_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1276, 819);
            this.Controls.Add(this.Admin);
            this.Controls.Add(this.Driver);
            this.Controls.Add(this.Passenger);
            this.Controls.Add(this.uber);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "MainForm";
            this.Text = "Uber";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label uber;
        private System.Windows.Forms.Button Passenger;
        private System.Windows.Forms.Button Driver;
        private System.Windows.Forms.Button Admin;
    }
}