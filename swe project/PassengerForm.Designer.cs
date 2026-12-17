
namespace swe_project
{
    partial class PassengerForm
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
            this.RequestRide = new System.Windows.Forms.Button();
            this.CancelRide = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.View_Profile = new System.Windows.Forms.Button();
            this.Back = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // RequestRide
            // 
            this.RequestRide.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.RequestRide.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RequestRide.Location = new System.Drawing.Point(28, 350);
            this.RequestRide.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.RequestRide.Name = "RequestRide";
            this.RequestRide.Size = new System.Drawing.Size(253, 75);
            this.RequestRide.TabIndex = 0;
            this.RequestRide.Text = "Request Ride";
            this.RequestRide.UseVisualStyleBackColor = false;
            this.RequestRide.Click += new System.EventHandler(this.RequestRide_Click);
            // 
            // CancelRide
            // 
            this.CancelRide.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.CancelRide.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CancelRide.Location = new System.Drawing.Point(28, 470);
            this.CancelRide.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CancelRide.Name = "CancelRide";
            this.CancelRide.Size = new System.Drawing.Size(253, 78);
            this.CancelRide.TabIndex = 1;
            this.CancelRide.Text = "Cancel Ride";
            this.CancelRide.UseVisualStyleBackColor = false;
            this.CancelRide.Click += new System.EventHandler(this.CancelRide_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Black", 35F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(404, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 83);
            this.label1.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Berlin Sans FB Demi", 18F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(429, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(237, 35);
            this.label2.TabIndex = 18;
            this.label2.Text = "Passenger panel";
            // 
            // View_Profile
            // 
            this.View_Profile.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.View_Profile.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.View_Profile.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.View_Profile.Location = new System.Drawing.Point(28, 223);
            this.View_Profile.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.View_Profile.Name = "View_Profile";
            this.View_Profile.Size = new System.Drawing.Size(253, 73);
            this.View_Profile.TabIndex = 19;
            this.View_Profile.Text = "View Profile";
            this.View_Profile.UseVisualStyleBackColor = false;
            this.View_Profile.Click += new System.EventHandler(this.View_Profile_Click);
            // 
            // Back
            // 
            this.Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.Back.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Back.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Back.Location = new System.Drawing.Point(11, 10);
            this.Back.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(129, 40);
            this.Back.TabIndex = 20;
            this.Back.Text = "Back";
            this.Back.UseVisualStyleBackColor = false;
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // PassengerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1156, 669);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.View_Profile);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CancelRide);
            this.Controls.Add(this.RequestRide);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "PassengerForm";
            this.Text = "Passenger Panel";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button RequestRide;
        private System.Windows.Forms.Button CancelRide;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button View_Profile;
        private System.Windows.Forms.Button Back;
    }
}

