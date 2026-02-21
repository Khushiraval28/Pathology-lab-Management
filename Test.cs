using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Home_Page
{
    public partial class Test : Form
    {
        private string connectionString = "server=localhost; uid=root; database=lab";

        public Test()
        {
            InitializeComponent();
            LoadAutoComplete();
            ShowAllTests(); // Automatically loads all tests when the form starts
        }

        // ✅ Show all test records in the DataGridView
        private void ShowAllTests()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM testdetails";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading tests: " + ex.Message);
                }
            }
        }

        // ✅ Search test records based on user input
        private void SearchTest()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM testdetails WHERE test_name LIKE @test_name OR id LIKE @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@test_name", "%" + txtSearch.Text.Trim() + "%");
                    cmd.Parameters.AddWithValue("@id", "%" + txtSearch.Text.Trim() + "%");
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching tests: " + ex.Message);
                }
            }
        }

        // ✅ Fix for 'button2_Click' missing error (Show All button)
        private void button2_Click(object sender, EventArgs e)
        {
            ShowAllTests();
        }

        // ✅ Fix for 'button1_Click' missing error (Search button)
        private void button1_Click(object sender, EventArgs e)
        {
            SearchTest();
        }

        // ✅ AutoComplete for Search Box (suggests test names)
        private void LoadAutoComplete()
        {
            try
            {
                AutoCompleteStringCollection autoCompleteCollection = new AutoCompleteStringCollection();

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT test_name FROM testdetails";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            autoCompleteCollection.Add(reader["test_name"].ToString());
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

        


        private void DELETE_Click(object sender, EventArgs e)
        { 
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    int selectedTestId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);

                    DialogResult result = MessageBox.Show("Are you sure you want to delete this test?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        using (MySqlConnection conn = new MySqlConnection(connectionString))
                        {
                            try
                            {
                                conn.Open();
                                string query = "DELETE FROM testdetails WHERE id = @id";
                                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                                {
                                    cmd.Parameters.AddWithValue("@id", selectedTestId);
                                    cmd.ExecuteNonQuery();
                                }

                                MessageBox.Show("Test deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                ShowAllTests();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Error deleting test: " + ex.Message);
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a test to delete.");
                }
            }

        private void UPDATE_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int selectedTestId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
                string selectedTestName = dataGridView1.SelectedRows[0].Cells["test_name"].Value.ToString();
                string normalRange = dataGridView1.SelectedRows[0].Cells["normal_range"].Value.ToString();
                string cost = dataGridView1.SelectedRows[0].Cells["cost"].Value.ToString();
                string unit = dataGridView1.SelectedRows[0].Cells["unit"].Value.ToString();
                string description = dataGridView1.SelectedRows[0].Cells["description"].Value.ToString();

                // ✅ Open TestAdd in Edit Mode
                TestAdd testForm = new TestAdd(selectedTestId, selectedTestName, normalRange, cost, unit, description);

                if (testForm.ShowDialog() == DialogResult.OK)
                {
                    ShowAllTests();  // ✅ Refresh DataGridView after updating
                }
            }
            else
            {
                MessageBox.Show("Please select a test to update.");
            }
        }


        private void ADD_Click(object sender, EventArgs e)
        {
            TestAdd testForm = new TestAdd();

            if (testForm.ShowDialog() == DialogResult.OK)
            {
                ShowAllTests(); // ✅ Refresh DataGridView after adding a new test
            }
        }

        private void Test_Load(object sender, EventArgs e)
        {

        }
    }
}



