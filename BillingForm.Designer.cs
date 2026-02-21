namespace Home_Page
{
    partial class BillingForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblPatientName;
        private System.Windows.Forms.Label lblDoctorName;
        private System.Windows.Forms.Label lblTests;
        private System.Windows.Forms.Label lblTotalCharges;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblVisitCharges;
        private System.Windows.Forms.Label lblPaidAmount;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.Label lblPaidDate;
        private System.Windows.Forms.Label lblPaymentMode;
        private System.Windows.Forms.TextBox txtPatientName;
        private System.Windows.Forms.TextBox txtDoctorName;
        private System.Windows.Forms.TextBox txtTests;
        private System.Windows.Forms.TextBox txtTotalCharges;
        private System.Windows.Forms.TextBox txtDiscount;
        private System.Windows.Forms.TextBox txtVisitCharges;
        private System.Windows.Forms.TextBox txtPaidAmount;
        private System.Windows.Forms.TextBox txtBalance;
        private System.Windows.Forms.DateTimePicker dtpPaidDate;
        private System.Windows.Forms.ComboBox cmbPaymentMode;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnGeneratePDF; 
        /// <summary>
        /// Required designer variable.
        /// </summary>
 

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
        private void InitializeComponent()
        {
            this.lblPatientName = new System.Windows.Forms.Label();
            this.txtPatientName = new System.Windows.Forms.TextBox();
            this.lblDoctorName = new System.Windows.Forms.Label();
            this.txtDoctorName = new System.Windows.Forms.TextBox();
            this.lblTests = new System.Windows.Forms.Label();
            this.txtTests = new System.Windows.Forms.TextBox();
            this.lblTotalCharges = new System.Windows.Forms.Label();
            this.txtTotalCharges = new System.Windows.Forms.TextBox();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            this.lblVisitCharges = new System.Windows.Forms.Label();
            this.txtVisitCharges = new System.Windows.Forms.TextBox();
            this.lblPaidAmount = new System.Windows.Forms.Label();
            this.txtPaidAmount = new System.Windows.Forms.TextBox();
            this.lblBalance = new System.Windows.Forms.Label();
            this.txtBalance = new System.Windows.Forms.TextBox();
            this.lblPaidDate = new System.Windows.Forms.Label();
            this.dtpPaidDate = new System.Windows.Forms.DateTimePicker();
            this.lblPaymentMode = new System.Windows.Forms.Label();
            this.cmbPaymentMode = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnGeneratePDF = new System.Windows.Forms.Button(); // Initialize new button
            this.SuspendLayout();

            int labelX = 20, textBoxX = 150, startY = 20, spacing = 35;

            // Labels and TextBoxes Layout
            this.lblPatientName.Location = new System.Drawing.Point(labelX, startY);
            this.lblPatientName.Text = "Patient Name:";
            this.txtPatientName.Location = new System.Drawing.Point(textBoxX, startY);
            this.txtPatientName.Enabled = false; // Prevent editing patient name

            this.lblDoctorName.Location = new System.Drawing.Point(labelX, startY + spacing);
            this.lblDoctorName.Text = "Doctor Name:";
            this.txtDoctorName.Location = new System.Drawing.Point(textBoxX, startY + spacing);

            this.lblTests.Location = new System.Drawing.Point(labelX, startY + spacing * 2);
            this.lblTests.Text = "Tests:";
            this.txtTests.Location = new System.Drawing.Point(textBoxX, startY + spacing * 2);

            this.lblTotalCharges.Location = new System.Drawing.Point(labelX, startY + spacing * 3);
            this.lblTotalCharges.Text = "Total Charges:";
            this.txtTotalCharges.Location = new System.Drawing.Point(textBoxX, startY + spacing * 3);

            this.lblDiscount.Location = new System.Drawing.Point(labelX, startY + spacing * 4);
            this.lblDiscount.Text = "Discount:";
            this.txtDiscount.Location = new System.Drawing.Point(textBoxX, startY + spacing * 4);

            this.lblVisitCharges.Location = new System.Drawing.Point(labelX, startY + spacing * 5);
            this.lblVisitCharges.Text = "Visit Charges:";
            this.txtVisitCharges.Location = new System.Drawing.Point(textBoxX, startY + spacing * 5);

            this.lblPaidAmount.Location = new System.Drawing.Point(labelX, startY + spacing * 6);
            this.lblPaidAmount.Text = "Paid Amount:";
            this.txtPaidAmount.Location = new System.Drawing.Point(textBoxX, startY + spacing * 6);

            this.lblBalance.Location = new System.Drawing.Point(labelX, startY + spacing * 7);
            this.lblBalance.Text = "Balance:";
            this.txtBalance.Location = new System.Drawing.Point(textBoxX, startY + spacing * 7);
            this.txtBalance.ReadOnly = true; // Balance should not be manually edited

            this.lblPaidDate.Location = new System.Drawing.Point(labelX, startY + spacing * 8);
            this.lblPaidDate.Text = "Paid Date:";
            this.dtpPaidDate.Location = new System.Drawing.Point(textBoxX, startY + spacing * 8);

            this.lblPaymentMode.Location = new System.Drawing.Point(labelX, startY + spacing * 9);
            this.lblPaymentMode.Text = "Payment Mode:";
            this.cmbPaymentMode.Location = new System.Drawing.Point(textBoxX, startY + spacing * 9);
            this.cmbPaymentMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMode.Items.AddRange(new object[] { "Cash", "Credit Card", "Debit Card", "Online Transfer" });

            // Save Button
            this.btnSave.Location = new System.Drawing.Point(textBoxX, startY + spacing * 10);
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // Generate PDF Button (New)
            this.btnGeneratePDF.Location = new System.Drawing.Point(textBoxX, startY + spacing * 11);
            this.btnGeneratePDF.Size = new System.Drawing.Size(100, 30);
            this.btnGeneratePDF.Text = "Generate PDF";
            this.btnGeneratePDF.UseVisualStyleBackColor = true;
            this.btnGeneratePDF.Click += new System.EventHandler(this.btnGeneratePDF_Click); // Attach event handler

            // Form Properties
            this.ClientSize = new System.Drawing.Size(400, 550); // Increased size for new button
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnGeneratePDF); // Add new button to form
            this.Controls.Add(this.lblPatientName);
            this.Controls.Add(this.txtPatientName);
            this.Controls.Add(this.lblDoctorName);
            this.Controls.Add(this.txtDoctorName);
            this.Controls.Add(this.lblTests);
            this.Controls.Add(this.txtTests);
            this.Controls.Add(this.lblTotalCharges);
            this.Controls.Add(this.txtTotalCharges);
            this.Controls.Add(this.lblDiscount);
            this.Controls.Add(this.txtDiscount);
            this.Controls.Add(this.lblVisitCharges);
            this.Controls.Add(this.txtVisitCharges);
            this.Controls.Add(this.lblPaidAmount);
            this.Controls.Add(this.txtPaidAmount);
            this.Controls.Add(this.lblBalance);
            this.Controls.Add(this.txtBalance);
            this.Controls.Add(this.lblPaidDate);
            this.Controls.Add(this.dtpPaidDate);
            this.Controls.Add(this.lblPaymentMode);
            this.Controls.Add(this.cmbPaymentMode);
            this.Name = "BillingForm";
            this.Text = "Billing Page";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

