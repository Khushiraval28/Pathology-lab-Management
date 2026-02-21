using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Diagnostics;

namespace Home_Page
{
    public partial class Report : Form
    {
        private MySqlConnection conn;
        string connectionString = "server=localhost;database=lab;uid=root;";

        public Report()
        {
            InitializeComponent();
            conn = new MySqlConnection(connectionString);
            LoadPatientNames();
        }

        private void LoadPatientNames()
        {
            try
            {
                conn.Open();
                string query = "SELECT DISTINCT PatientName FROM medical_records";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                AutoCompleteStringCollection collection = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    collection.Add(reader["PatientName"].ToString());
                }
                reader.Close();
                conn.Close();

                txtPatientName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtPatientName.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtPatientName.AutoCompleteCustomSource = collection;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading patient names: " + ex.Message);
            }
        }

        private void txtPatientName_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtPatientName.Text))
            {
                LoadPatientDetails(txtPatientName.Text);
            }
        }

        private void LoadPatientDetails(string patientName)
        {
            string query = "SELECT patientdetails.Age, patientdetails.Gender, medical_records.DoctorName, medical_records.Tests " +
                           "FROM medical_records " +
                           "JOIN patientdetails ON patientdetails.Name = medical_records.PatientName " +
                           "WHERE medical_records.PatientName = @PatientName";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PatientName", patientName);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtAge.Text = reader["Age"].ToString();
                            txtSex.Text = reader["Gender"].ToString();
                            txtDoctorName.Text = reader["DoctorName"].ToString();
                            string tests = reader["Tests"].ToString();
                            PopulateTestsGrid(tests);
                        }
                    }
                }
            }
        }

        private void PopulateTestsGrid(string tests)
        {
            dgvTests.Rows.Clear();

            if (dgvTests.Columns.Count == 0)
            {
                dgvTests.Columns.Add("TestName", "Test Name");
                dgvTests.Columns.Add("Result", "Result");
                dgvTests.Columns.Add("NormalRange", "Normal Range");
                dgvTests.Columns.Add("Unit", "Unit");
            }

            string[] testList = tests.Split(',');

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                foreach (string test in testList)
                {
                    string query = "SELECT normal_range, unit FROM testdetails WHERE test_name = @TestName";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TestName", test.Trim());

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string normalRange = reader["normal_range"].ToString();
                                string unit = reader["unit"].ToString();
                                dgvTests.Rows.Add(test.Trim(), "", normalRange, unit);
                            }
                        }
                    }
                }
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            try
            {
                string patientName = txtPatientName.Text;
                string age = txtAge.Text;
                string sex = txtSex.Text;
                string doctorName = txtDoctorName.Text;

                DataTable testResults = new DataTable();
                testResults.Columns.Add("Test Name");
                testResults.Columns.Add("Result");
                testResults.Columns.Add("Normal Range");

                foreach (DataGridViewRow row in dgvTests.Rows)
                {
                    if (row.Cells["TestName"].Value != null)
                    {
                        string testName = row.Cells["TestName"].Value.ToString();
                        string result = row.Cells["Result"].Value?.ToString() ?? "";
                        string normalRange = row.Cells["NormalRange"].Value?.ToString() ?? "";

                        testResults.Rows.Add(testName, result, normalRange);
                    }
                }

                ReportPreviewForm previewForm = new ReportPreviewForm(patientName, age, sex, doctorName, testResults);
                if (previewForm.ShowDialog() == DialogResult.OK)
                {
                    txtPatientName.Text = previewForm.PatientName;
                    txtAge.Text = previewForm.Age;
                    txtSex.Text = previewForm.Sex;
                    txtDoctorName.Text = previewForm.DoctorName;

                    dgvTests.Columns.Clear();
                    dgvTests.AutoGenerateColumns = false;

                    dgvTests.Columns.Add("TestName", "Test Name");
                    dgvTests.Columns.Add("Result", "Result");
                    dgvTests.Columns.Add("NormalRange", "Normal Range");

                    dgvTests.Rows.Clear();
                    foreach (DataRow row in previewForm.TestResults.Rows)
                    {
                        dgvTests.Rows.Add(row["Test Name"], row["Result"], row["Normal Range"]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening preview: " + ex.Message);
            }
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            try
            {
                string tempFilePath = Path.Combine(Path.GetTempPath(), "preview.pdf");

                // Close file if already open
                if (File.Exists(tempFilePath))
                {
                    CloseFileIfInUse(tempFilePath);
                    File.Delete(tempFilePath);
                }

                using (FileStream fs = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    Document doc = new Document();
                    PdfWriter.GetInstance(doc, fs);
                    doc.Open();

                    Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                    Font normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);
                    Font redFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.RED);

                    doc.Add(new Paragraph("Pathology Lab Report", headerFont));
                    doc.Add(new Paragraph("Patient Name: " + txtPatientName.Text, normalFont));
                    doc.Add(new Paragraph("Age: " + txtAge.Text + "   Sex: " + txtSex.Text, normalFont));
                    doc.Add(new Paragraph("Doctor: " + txtDoctorName.Text, normalFont));
                    doc.Add(new Paragraph("\nTest Results:\n", headerFont));

                    PdfPTable table = new PdfPTable(3);
                    table.WidthPercentage = 100;
                    table.SetWidths(new float[] { 3, 2, 2 });

                    table.AddCell(new Phrase("Test Name", headerFont));
                    table.AddCell(new Phrase("Result", headerFont));
                    table.AddCell(new Phrase("Normal Range", headerFont));

                    foreach (DataGridViewRow row in dgvTests.Rows)
                    {
                        if (row.Cells["TestName"].Value != null)
                        {
                            string testName = row.Cells["TestName"].Value.ToString();
                            string resultStr = row.Cells["Result"].Value?.ToString()?.Trim() ?? "-";
                            string normalRange = row.Cells["NormalRange"].Value?.ToString()?.Trim() ?? "-";

                            Font resultFont = normalFont; // Default font

                            // 🛠️ Check if result is numeric
                            if (double.TryParse(resultStr, out double resultValue))
                            {
                                if (normalRange.Contains("-") && !normalRange.Contains("(")) // Standard Range (e.g., 70-99)
                                {
                                    string[] rangeParts = normalRange.Split('-');
                                    if (rangeParts.Length == 2 &&
                                        double.TryParse(rangeParts[0].Trim(), out double minValue) &&
                                        double.TryParse(rangeParts[1].Trim(), out double maxValue))
                                    {
                                        if (resultValue < minValue || resultValue > maxValue)
                                            resultFont = redFont; // Out of range → Highlight red
                                    }
                                }
                                else if (normalRange.Contains("<")) // Less than condition (e.g., <140)
                                {
                                    string numPart = normalRange.Replace("<", "").Trim();
                                    if (double.TryParse(numPart, out double maxValue) && resultValue >= maxValue)
                                        resultFont = redFont; // Highlight red if greater
                                }
                                else if (normalRange.Contains("(M)") || normalRange.Contains("(F)")) // Gender-based range (e.g., 13-17 (M), 12-15 (F))
                                {
                                    string gender = txtSex.Text.Trim().ToUpper(); // Get patient gender
                                    string[] genderRanges = normalRange.Split(',');

                                    foreach (string range in genderRanges)
                                    {
                                        if (range.Contains("(M)") && gender == "M" || range.Contains("(F)") && gender == "F")
                                        {
                                            string numRange = range.Replace("(M)", "").Replace("(F)", "").Trim();
                                            string[] parts = numRange.Split('-');
                                            if (parts.Length == 2 &&
                                                double.TryParse(parts[0].Trim(), out double minValue) &&
                                                double.TryParse(parts[1].Trim(), out double maxValue))
                                            {
                                                if (resultValue < minValue || resultValue > maxValue)
                                                    resultFont = redFont; // Out of range → Highlight red
                                            }
                                            break;
                                        }
                                    }
                                }
                            }

                            table.AddCell(new Phrase(testName, normalFont));
                            table.AddCell(new Phrase(resultStr, resultFont)); // Apply red font if abnormal
                            table.AddCell(new Phrase(normalRange, normalFont));
                        }
                    }

                    doc.Add(table);
                    doc.Close();
                } // FileStream closes here automatically

                System.Threading.Thread.Sleep(500); // Delay to release file lock

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = tempFilePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating report: " + ex.Message);
            }
        }

        // Function to close processes using the file
        private void CloseFileIfInUse(string filePath)
        {
            foreach (var process in System.Diagnostics.Process.GetProcesses())
            {
                try
                {
                    if (!process.HasExited)
                    {
                        foreach (ProcessModule module in process.Modules)
                        {
                            if (module.FileName.Equals(filePath, StringComparison.OrdinalIgnoreCase))
                            {
                                process.Kill();
                                process.WaitForExit();
                                return;
                            }
                        }
                    }
                }
                catch { /* Ignore access denied errors */ }
            }
        }

    }
}
