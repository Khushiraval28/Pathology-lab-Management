using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Home_Page
{
    public partial class DoctorDB : Form
    {
        private string connectionString = "server=localhost; uid=root; database=lab";

        public DoctorDB()
        {
            InitializeComponent();
            LoadAutoComplete();
            ShowAllDoctors(); // Automatically loads all doctors when the form starts
        }

        // ✅ Show all doctor records in the DataGridView
        private void ShowAllDoctors()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM doctordetails";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading doctors: " + ex.Message);
                }
            }
        }
        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            SearchDoctor();
        }
        private void DoctorDB_Load(object sender, EventArgs e)
        {
            ShowAllDoctor();
        }
        private void ShowAllDoctor()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM doctordetails";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading doctor records: " + ex.Message);
                }
            }
        }



        // ✅ Search doctor records based on user input
        private void SearchDoctor()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM doctordetails WHERE DoctorName LIKE @DoctorName OR DoctorId LIKE @DoctorId";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DoctorName", "%" + txtSearch.Text.Trim() + "%");
                    cmd.Parameters.AddWithValue("@DoctorId", "%" + txtSearch.Text.Trim() + "%");
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching doctors: " + ex.Message);
                }
            }
        }

        // ✅ AutoComplete for Search Box (suggests doctor names)
        private void LoadAutoComplete()
        {
            try
            {
                AutoCompleteStringCollection autoCompleteCollection = new AutoCompleteStringCollection();
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT DoctorName FROM doctordetails";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            autoCompleteCollection.Add(reader["DoctorName"].ToString());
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

        // ✅ Add New Doctor
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Doctor doctorForm = new Doctor();
            if (doctorForm.ShowDialog() == DialogResult.OK)
            {
                ShowAllDoctors(); // Refresh DataGridView after adding a new doctor
            }
        }

        // ✅ Search Button Click
        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchDoctor();
        }

        // ✅ Show All Button Click
        private void btnShowAll_Click_1(object sender, EventArgs e)
        {

            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand("SELECT * FROM doctordetails", conn);
                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        System.Data.DataTable dt = new System.Data.DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ✅ Delete Selected Doctor
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int selectedDoctorId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["DoctorId"].Value);

                DialogResult result = MessageBox.Show("Are you sure you want to delete this doctor?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        try
                        {
                            conn.Open();
                            string query = "DELETE FROM doctordetails WHERE DoctorId = @DoctorId";
                            using (MySqlCommand cmd = new MySqlCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@DoctorId", selectedDoctorId);
                                cmd.ExecuteNonQuery();
                            }

                            MessageBox.Show("Doctor deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ShowAllDoctors();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error deleting doctor: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a doctor to delete.");
            }
        }

        // ✅ Update Selected Doctor
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int selectedDoctorId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["DoctorId"].Value);
                string doctorName = dataGridView1.SelectedRows[0].Cells["DoctorName"].Value.ToString();
                string qualification = dataGridView1.SelectedRows[0].Cells["Qualification"].Value.ToString();
                string commission = dataGridView1.SelectedRows[0].Cells["Commission"].Value.ToString();
                string email = dataGridView1.SelectedRows[0].Cells["EmailID"].Value.ToString();
                string mobile = dataGridView1.SelectedRows[0].Cells["MobileNo"].Value.ToString();
                string address = dataGridView1.SelectedRows[0].Cells["Address"].Value.ToString();
               

                // Open Doctor form in Edit Mode
                Doctor updateDoctorForm = new Doctor(selectedDoctorId, doctorName, qualification, commission, email, mobile, address);
                if (updateDoctorForm.ShowDialog() == DialogResult.OK)
                {
                    ShowAllDoctors();  // ✅ Refresh DataGridView after updating
                }
            }
            else
            {
                MessageBox.Show("Please select a doctor to update.");
            }
        }

        
    }

}
