using iTextSharp.text.pdf;
using iTextSharp.text;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using System.IO;

namespace Home_Page
{
    public partial class BillingForm : Form
    {
        private string connectionString = "server=localhost;database=lab;uid=root;";
        private string selectedPatientName;
        private decimal testCostSum = 0;
        private Bill billForm; // ✅ Change reference to Bill instead of Form1

        public BillingForm(string patientName, Bill parentForm) // ✅ Accept Bill instead of Form1
        {
            InitializeComponent();
            selectedPatientName = patientName;
            billForm = parentForm; // ✅ Store the reference to Bill
            this.Load += new EventHandler(BillingForm_Load);
        }

        private void BillingForm_Load(object sender, EventArgs e)
        {
            txtDiscount.Text = "0";
            txtVisitCharges.Text = "0";
            txtPaidAmount.Text = "0";
            txtTotalCharges.Text = "0";

            LoadBillingDetails();
            AttachTextChangedEvents();
        }
    

    private void LoadBillingDetails()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM medical_records WHERE PatientName = @PatientName";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@PatientName", selectedPatientName);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtPatientName.Text = reader["PatientName"].ToString();
                        txtDoctorName.Text = reader["DoctorName"].ToString();
                        txtTests.Text = reader["Tests"].ToString();
                        txtDiscount.Text = reader["Discount"].ToString();
                        txtVisitCharges.Text = reader["VisitCharges"].ToString();
                        txtPaidAmount.Text = reader["PaidAmount"].ToString();
                        txtBalance.Text = reader["Balance"].ToString();
                        dtpPaidDate.Value = Convert.ToDateTime(reader["PaidDate"]);
                        cmbPaymentMode.Text = reader["PaymentMode"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("No record found for the selected patient.");
                    }
                    reader.Close();
                }

                CalculateTestCost();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading billing details: " + ex.Message);
            }
        }

        private void CalculateTestCost()
        {
            string[] testNames = txtTests.Text.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            testCostSum = 0;

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                foreach (string test in testNames)
                {
                    string trimmedTest = test.Trim();
                    string query = "SELECT Cost FROM testdetails WHERE test_name = @test_name";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@test_name", trimmedTest);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            testCostSum += Convert.ToDecimal(result);
                        }
                    }
                }
            }

            CalculateTotalCharges(null, null);
        }

        private void CalculateTotalCharges(object sender, EventArgs e)
        {
            decimal visitCharges = string.IsNullOrWhiteSpace(txtVisitCharges.Text) ? 0 : Convert.ToDecimal(txtVisitCharges.Text);
            decimal discount = string.IsNullOrWhiteSpace(txtDiscount.Text) ? 0 : Convert.ToDecimal(txtDiscount.Text);

            decimal totalCharges = (testCostSum + visitCharges) - discount;
            txtTotalCharges.Text = totalCharges.ToString("0.00");

            CalculateBalance(null, null);
        }

        private void CalculateBalance(object sender, EventArgs e)
        {
            decimal totalCharges = string.IsNullOrWhiteSpace(txtTotalCharges.Text) ? 0 : Convert.ToDecimal(txtTotalCharges.Text);
            decimal discount = string.IsNullOrWhiteSpace(txtDiscount.Text) ? 0 : Convert.ToDecimal(txtDiscount.Text);
            decimal visitCharges = string.IsNullOrWhiteSpace(txtVisitCharges.Text) ? 0 : Convert.ToDecimal(txtVisitCharges.Text);
            decimal paidAmount = string.IsNullOrWhiteSpace(txtPaidAmount.Text) ? 0 : Convert.ToDecimal(txtPaidAmount.Text);

            decimal finalAmount = (totalCharges + visitCharges) - discount;
            decimal balance = finalAmount - paidAmount;

            txtBalance.Text = balance.ToString("0.00");
        }




        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"UPDATE medical_records 
               SET DoctorName=@DoctorName, TotalCharges=@TotalCharges, Discount=@Discount, 
                   VisitCharges=@VisitCharges, PaidAmount=@PaidAmount, Balance=@Balance, 
                   PaidDate=@PaidDate, PaymentMode=@PaymentMode 
               WHERE PatientName=@PatientName";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PatientName", selectedPatientName);
                        cmd.Parameters.AddWithValue("@DoctorName", txtDoctorName.Text);

                        // ✅ Fix: Prevent crash if user enters invalid numbers
                        decimal totalCharges, discount, visitCharges, paidAmount, balance;
                        decimal.TryParse(txtTotalCharges.Text, out totalCharges);
                        decimal.TryParse(txtDiscount.Text, out discount);
                        decimal.TryParse(txtVisitCharges.Text, out visitCharges);
                        decimal.TryParse(txtPaidAmount.Text, out paidAmount);
                        decimal.TryParse(txtBalance.Text, out balance);

                        cmd.Parameters.AddWithValue("@TotalCharges", totalCharges);
                        cmd.Parameters.AddWithValue("@Discount", discount);
                        cmd.Parameters.AddWithValue("@VisitCharges", visitCharges);
                        cmd.Parameters.AddWithValue("@PaidAmount", paidAmount);
                        cmd.Parameters.AddWithValue("@Balance", balance);
                        cmd.Parameters.AddWithValue("@PaidDate", dtpPaidDate.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@PaymentMode", cmbPaymentMode.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Billing details updated successfully.");

                            // ✅ Fix: Refresh DataGridView in Bill form instead of Form1
                            Bill billForm = Application.OpenForms["Bill"] as Bill;
                            if (billForm != null)
                            {
                                billForm.RefreshPatientData(); // ✅ Refresh the DataGridView in Bill form
                            }

                            this.Close(); // Close BillingForm
                        }
                        else
                        {
                            MessageBox.Show("No records updated. Please check the patient name.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving billing details: " + ex.Message);
            }
        }


        private void btnGeneratePDF_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "PDF Files|*.pdf",
                    Title = "Save Billing Report",
                    FileName = "Billing_Report.pdf"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveFileDialog.FileName;

                    // Creating PDF Document
                    Document document = new Document();
                    PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                    document.Open();

                    // Adding Content
                    Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                    Paragraph title = new Paragraph("Pathology Lab Billing Report", titleFont);
                    title.Alignment = Element.ALIGN_CENTER;
                    document.Add(title);

                    document.Add(new Paragraph("\n"));

                    // Billing Details
                    document.Add(new Paragraph("Patient Name: " + txtPatientName.Text));
                    document.Add(new Paragraph("Doctor Name: " + txtDoctorName.Text));
                    document.Add(new Paragraph("Tests: " + txtTests.Text));
                    document.Add(new Paragraph("Total Charges: " + txtTotalCharges.Text));
                    document.Add(new Paragraph("Discount: " + txtDiscount.Text));
                    document.Add(new Paragraph("Visit Charges: " + txtVisitCharges.Text));
                    document.Add(new Paragraph("Paid Amount: " + txtPaidAmount.Text));
                    document.Add(new Paragraph("Balance: " + txtBalance.Text));
                    document.Add(new Paragraph("Paid Date: " + dtpPaidDate.Value.ToString("yyyy-MM-dd")));
                    document.Add(new Paragraph("Payment Mode: " + cmbPaymentMode.SelectedItem?.ToString()));

                    document.Close();

                    MessageBox.Show("Billing report saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void AttachTextChangedEvents()
        {
            txtTests.TextChanged += (s, e) => CalculateTestCost();
            txtDiscount.TextChanged += new EventHandler(CalculateTotalCharges);
            txtVisitCharges.TextChanged += new EventHandler(CalculateTotalCharges);
            txtPaidAmount.TextChanged += new EventHandler(CalculateBalance);
        }
    }
}

