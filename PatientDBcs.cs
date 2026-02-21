using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Home_Page
{
    public partial class PatientDBcs : Form
    {
        private string connectionString = "server=localhost; uid=root; database=lab"; // Move this to App.config for security

        public PatientDBcs()
        {
            InitializeComponent();
            LoadAutoComplete();
            ShowAllPatients(); // Load all patients on startup
        }

        // ✅ Show all patients in the DataGridView
        private void ShowAllPatients()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM patientdetails";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading patients: " + ex.Message);
                }
            }
        }

        // ✅ Search patients based on user input
        private void SearchPatient()
        {
            string searchInput = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(searchInput))
            {
                MessageBox.Show("Please enter a valid search term.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM patientdetails WHERE Name LIKE @PatientName OR PatientId LIKE @PatientId";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@PatientName", "%" + searchInput + "%");
                    cmd.Parameters.AddWithValue("@PatientId", "%" + searchInput + "%");

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No records found.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching patients: " + ex.Message);
                }
            }
        }

        // ✅ AutoComplete for Search Box
        private void LoadAutoComplete()
        {
            try
            {
                AutoCompleteStringCollection autoCompleteCollection = new AutoCompleteStringCollection();
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT Name FROM patientdetails";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            autoCompleteCollection.Add(reader["Name"].ToString());
                        }
                    }
                }

                txtSearch.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtSearch.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtSearch.AutoCompleteCustomSource = autoCompleteCollection;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading AutoComplete: " + ex.Message);
            }
        }

        // ✅ Add New Patient
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Patient patientForm = new Patient();
            if (patientForm.ShowDialog() == DialogResult.OK)
            {
                ShowAllPatients(); // Refresh DataGridView
            }
        }

        // ✅ Delete Selected Patients (Allows multiple deletions)
        private void btnDelete_Click(object sender, EventArgs e)
    
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int selectedPatientId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["PatientId"].Value);

                DialogResult result = MessageBox.Show("Are you sure you want to delete this patient?",
                                                      "Confirm Deletion",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        try
                        {
                            conn.Open();
                            string query = "DELETE FROM patientdetails WHERE PatientId = @PatientId";
                            using (MySqlCommand cmd = new MySqlCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@PatientId", selectedPatientId);
                                int rowsAffected = cmd.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Patient deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    ShowAllPatients();
                                }
                                else
                                {
                                    MessageBox.Show("No patient found with this ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error deleting patient: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a patient to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // ✅ Ensure SelectedRow is valid
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                if (selectedRow == null || selectedRow.Cells["PatientId"].Value == null)
                {
                    MessageBox.Show("Error: Selected row is invalid or missing PatientId.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ✅ Extract data safely
                int patientId = Convert.ToInt32(selectedRow.Cells["PatientId"].Value);
                string name = selectedRow.Cells["Name"].Value?.ToString() ?? "Unknown";
                string gender = selectedRow.Cells["Gender"].Value?.ToString() ?? "Unknown";
                DateTime birthDate;
                if (!DateTime.TryParse(selectedRow.Cells["DateOfBirth"].Value?.ToString(), out birthDate))
                {
                    birthDate = DateTime.MinValue; // Default if invalid
                }
                string address = selectedRow.Cells["Address"].Value?.ToString() ?? "";
                string location = selectedRow.Cells["Location"].Value?.ToString() ?? "";
                string email = selectedRow.Cells["EmailID"].Value?.ToString() ?? "";
                int age = int.TryParse(selectedRow.Cells["Age"].Value?.ToString(), out int tempAge) ? tempAge : 0;
                string contact = selectedRow.Cells["ContactNo"].Value?.ToString() ?? "";
                bool sendMessage = selectedRow.Cells["SendMessage"].Value?.ToString().Equals("Yes", StringComparison.OrdinalIgnoreCase) ?? false;

                // ✅ Ensure the Patient Form Constructor Exists
                Patient patientForm = new Patient(patientId, name, gender, birthDate.ToString("yyyy-MM-dd"), address, location, email, age, contact, sendMessage);

                if (patientForm.ShowDialog() == DialogResult.OK)
                {
                    ShowAllPatients(); // Refresh DataGridView
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating record: {ex.Message}\n{ex.StackTrace}", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
            SearchPatient();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowAllPatients();
        }
    }

    // ✅ Patient Model (for cleaner code)
    public class PatientModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public string BirthDate { get; set; }
        public string Address { get; set; }
        public string Location { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
        public string Contact { get; set; }
        public bool SendMessage { get; set; }
    }
}
