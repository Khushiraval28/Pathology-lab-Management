using System.Windows.Forms;

namespace Home_Page
{
    partial class ReportPreviewForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtPatientName;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.TextBox txtSex;
        private System.Windows.Forms.TextBox txtDoctorName;
        private System.Windows.Forms.DataGridView dgvTestResults;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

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
            this.txtPatientName = new System.Windows.Forms.TextBox();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.txtSex = new System.Windows.Forms.TextBox();
            this.txtDoctorName = new System.Windows.Forms.TextBox();
            this.dgvTestResults = new System.Windows.Forms.DataGridView();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTestResults)).BeginInit();
            this.SuspendLayout();
            // 
            // txtPatientName
            // 
            this.txtPatientName.Location = new System.Drawing.Point(120, 20);
            this.txtPatientName.Name = "txtPatientName";
            this.txtPatientName.Size = new System.Drawing.Size(200, 20);
            this.txtPatientName.TabIndex = 0;
            // 
            // txtAge
            // 
            this.txtAge.Location = new System.Drawing.Point(120, 50);
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(200, 20);
            this.txtAge.TabIndex = 1;
            // 
            // txtSex
            // 
            this.txtSex.Location = new System.Drawing.Point(120, 80);
            this.txtSex.Name = "txtSex";
            this.txtSex.Size = new System.Drawing.Size(200, 20);
            this.txtSex.TabIndex = 2;
            // 
            // txtDoctorName
            // 
            this.txtDoctorName.Location = new System.Drawing.Point(120, 110);
            this.txtDoctorName.Name = "txtDoctorName";
            this.txtDoctorName.Size = new System.Drawing.Size(200, 20);
            this.txtDoctorName.TabIndex = 3;
            // 
            // dgvTestResults
            // 
            this.dgvTestResults.AllowUserToAddRows = false;
            this.dgvTestResults.AllowUserToDeleteRows = false;
            this.dgvTestResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTestResults.Location = new System.Drawing.Point(20, 150);
            this.dgvTestResults.Name = "dgvTestResults";
            this.dgvTestResults.Size = new System.Drawing.Size(500, 200);
            this.dgvTestResults.TabIndex = 4;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(120, 370);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "Save & Close";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(250, 370);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // ReportPreviewForm
            // 
            this.ClientSize = new System.Drawing.Size(550, 420);
            this.Controls.Add(this.txtPatientName);
            this.Controls.Add(this.txtAge);
            this.Controls.Add(this.txtSex);
            this.Controls.Add(this.txtDoctorName);
            this.Controls.Add(this.dgvTestResults);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Name = "ReportPreviewForm";
            this.Text = "Edit Report Preview";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTestResults)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private void SetupDataGridView()
        {
            // Prevent duplicate columns
            if (dgvTestResults.Columns.Count == 0)
            {
                dgvTestResults.AutoGenerateColumns = false;
                dgvTestResults.Columns.Clear(); // Clear existing columns

                dgvTestResults.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "TestName",
                    HeaderText = "Test Name",
                    DataPropertyName = "TestName"
                });

                dgvTestResults.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Result",
                    HeaderText = "Result",
                    DataPropertyName = "Result"
                });

                dgvTestResults.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "NormalRange",
                    HeaderText = "Normal Range",
                    DataPropertyName = "NormalRange"
                });
            }

            // Set DataSource only after ensuring columns exist
            dgvTestResults.DataSource = null; // Reset to prevent duplication
            dgvTestResults.DataSource = TestResults;
        }
        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
    

        #endregion
    }
}