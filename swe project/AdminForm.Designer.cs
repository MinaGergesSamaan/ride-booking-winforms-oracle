
namespace swe_project
{
    partial class AdminForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.RideFare = new System.Windows.Forms.Button();
            this.EditVehicles = new System.Windows.Forms.Button();
            this.Back = new System.Windows.Forms.Button();
            this.PaymentStatusDetails = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Berlin Sans FB Demi", 18F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(400, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(227, 41);
            this.label1.TabIndex = 0;
            this.label1.Text = "Admin Panel";
            // 
            // RideFare
            // 
            this.RideFare.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.RideFare.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RideFare.Location = new System.Drawing.Point(12, 402);
            this.RideFare.Name = "RideFare";
            this.RideFare.Size = new System.Drawing.Size(287, 80);
            this.RideFare.TabIndex = 1;
            this.RideFare.Text = "Ride\'s Fare";
            this.RideFare.UseVisualStyleBackColor = false;
            this.RideFare.Click += new System.EventHandler(this.ViewRides_Click);
            // 
            // EditVehicles
            // 
            this.EditVehicles.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.EditVehicles.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EditVehicles.Location = new System.Drawing.Point(12, 260);
            this.EditVehicles.Name = "EditVehicles";
            this.EditVehicles.Size = new System.Drawing.Size(287, 85);
            this.EditVehicles.TabIndex = 2;
            this.EditVehicles.Text = "Edit Vehicles";
            this.EditVehicles.UseVisualStyleBackColor = false;
            // 
            // Back
            // 
            this.Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.Back.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Back.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Back.Location = new System.Drawing.Point(12, 12);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(145, 50);
            this.Back.TabIndex = 21;
            this.Back.Text = "Back";
            this.Back.UseVisualStyleBackColor = false;
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // PaymentStatusDetails
            // 
            this.PaymentStatusDetails.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.PaymentStatusDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.PaymentStatusDetails.Location = new System.Drawing.Point(12, 540);
            this.PaymentStatusDetails.Name = "PaymentStatusDetails";
            this.PaymentStatusDetails.Size = new System.Drawing.Size(287, 80);
            this.PaymentStatusDetails.TabIndex = 22;
            this.PaymentStatusDetails.Text = "Payment Status Details";
            this.PaymentStatusDetails.UseVisualStyleBackColor = false;
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1100, 785);
            this.Controls.Add(this.PaymentStatusDetails);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.EditVehicles);
            this.Controls.Add(this.RideFare);
            this.Controls.Add(this.label1);
            this.Name = "AdminForm";
            this.Text = "Admin Panel";
            this.Load += new System.EventHandler(this.AdminForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button RideFare;
        private System.Windows.Forms.Button EditVehicles;
        private System.Windows.Forms.Button Back;
        private System.Windows.Forms.Button PaymentStatusDetails;
    }
}