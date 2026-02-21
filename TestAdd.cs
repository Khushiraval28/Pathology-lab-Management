using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace Home_Page
{
    public partial class TestAdd : Form
    {
        private string connectionString = "server=localhost; uid=root; database=lab";
        private int? testId = null; // Null means adding a new test

        // ✅ Constructor for Adding a New Test
        public TestAdd()
        {
            InitializeComponent();
            button1.Click += new EventHandler(button1_Click);
        }

        // ✅ Constructor for Editing an Existing Test
        public TestAdd(int id, string testName, string normalRange, string cost, string unit, string description)
        {
            InitializeComponent();
            testId = id;
            button1.Click += new EventHandler(button1_Click);

            // Prefill fields
            textBox1.Text = testName;
            textBox5.Text = normalRange;
            textBox4.Text = cost;
            textBox3.Text = unit;
            textBox2.Text = description;
        }

        // ✅ Button Click Event Handler (Save or Update)
        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false; // Disable button to prevent duplicate clicks

            string testName = textBox1.Text.Trim();
            string normalRange = textBox5.Text.Trim();
            string cost = textBox4.Text.Trim();
            string unit = textBox3.Text.Trim();
            string description = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(testName))
            {
                button1.Enabled = true;
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.Connection = conn;

                    // ✅ Check if the test already exists before inserting
                    if (!testId.HasValue)
                    {
                        cmd.CommandText = "SELECT COUNT(*) FROM testdetails WHERE test_name=@test_name";
                        cmd.Parameters.AddWithValue("@test_name", testName);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        cmd.Parameters.Clear(); // Clear parameters for reuse

                        if (count > 0)
                        {
                            button1.Enabled = true; // Enable button again
                            return; // ❌ No action if test already exists
                        }
                    }

                    if (testId.HasValue)  // ✅ Update Existing Record
                    {
                        cmd.CommandText = "UPDATE testdetails SET test_name=@test_name, normal_range=@normal_range, " +
                                          "cost=@cost, unit=@unit, description=@description WHERE id=@id";
                        cmd.Parameters.AddWithValue("@id", testId.Value);
                    }
                    else  // ✅ Insert a New Record
                    {
                        cmd.CommandText = "INSERT INTO testdetails(test_name, normal_range, cost, unit, description) " +
                                          "VALUES(@test_name, @normal_range, @cost, @unit, @description)";
                    }

                    // Set parameters
                    cmd.Parameters.AddWithValue("@test_name", testName);
                    cmd.Parameters.AddWithValue("@normal_range", normalRange);
                    cmd.Parameters.AddWithValue("@cost", cost);
                    cmd.Parameters.AddWithValue("@unit", unit);
                    cmd.Parameters.AddWithValue("@description", description);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                catch (Exception)
                {
                    // ❌ No popups for errors, just silently handle them
                }
                finally
                {
                    button1.Enabled = true; // Re-enable button after operation
                }
            }
        }

        private void formPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
