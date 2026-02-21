using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Home_Page
{
    public partial class Form1 : Form
    {
        private List<CheckBox> testCheckBoxes = new List<CheckBox>();
        private Dictionary<string, int> testPrices = new Dictionary<string, int>();
        string str = "server=localhost; uid=root; database=lab";

        public Form1()
        {
            InitializeComponent();
            LoadTestsFromDatabase();
            LoadAutoCompleteForTextBox2();
            LoadAutoCompleteForTextBox3();
            txtDiscount.TextChanged += (s, e) => UpdateBalance();
            txtVisitingCharges.TextChanged += (s, e) => UpdateBalance();
            txtPaidAmount.TextChanged += (s, e) => UpdateBalance();
        }

        private void LoadTestsFromDatabase()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(str))
                {
                    conn.Open();
                    string query = "SELECT test_name, cost FROM testdetails";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        panelTests.Controls.Clear();
                        testCheckBoxes.Clear();
                        testPrices.Clear();
                        int y = 10;

                        while (reader.Read())
                        {
                            string testName = reader["test_name"].ToString();
                            int cost = Convert.ToInt32(reader["cost"]);
                            testPrices[testName] = cost;

                            CheckBox chk = new CheckBox
                            {
                                Text = testName,
                                Location = new System.Drawing.Point(10, y),
                                AutoSize = true
                            };

                            chk.CheckedChanged += Checkbox_CheckedChanged;
                            panelTests.Controls.Add(chk);
                            testCheckBoxes.Add(chk);
                            y += 25;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching tests: " + ex.Message);
            }
        }

        private void Checkbox_CheckedChanged(object sender, EventArgs e)
        {
            int total = 0;
            listBoxSelectedTests.Items.Clear();

            foreach (var chk in testCheckBoxes)
            {
                if (chk.Checked)
                {
                    listBoxSelectedTests.Items.Add($"{chk.Text} - {testPrices[chk.Text]}");
                    total += testPrices[chk.Text];
                }
            }

            txtTotalCharges.Text = total.ToString();
            UpdateBalance();
        }

        private void UpdateBalance()
        {
            int total = GetSafeInt(txtTotalCharges.Text); // Total test charges
            int discount = GetSafeInt(txtDiscount.Text); // Discount amount
            int visitCharges = GetSafeInt(txtVisitingCharges.Text); // Additional visit charges
            int paid = GetSafeInt(txtPaidAmount.Text); // Amount paid by patient

            int finalAmount = (total + visitCharges) - discount; // Calculate the final amount after adjustments
            int balance = finalAmount - paid; // Calculate remaining balance

            txtBalance.Text = balance.ToString(); // Update balance field
        }


        private int GetSafeInt(string input)
        {
            return int.TryParse(input, out int value) ? value : 0;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
            {
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(str))
                {
                    conn.Open();

                    string sql = "INSERT INTO medical_records ( PatientName, DoctorName, Tests, TotalCharges, Discount, VisitCharges, PaidAmount, Balance, Visit1, Visit2, Visit1Time, Visit2Time, PaidDate, BalancePaidDate, PaymentMode) " +
                                 "VALUES ( @PatientName, @DoctorName, @Tests, @TotalCharges, @Discount, @VisitCharges, @PaidAmount, @Balance, @Visit1, @Visit2, @Visit1Time, @Visit2Time, @PaidDate, @BalancePaidDate, @PaymentMode)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                    
                        cmd.Parameters.AddWithValue("@PatientName", textBox2.Text);
                        cmd.Parameters.AddWithValue("@DoctorName", textBox3.Text);

                        List<string> selectedTests = testCheckBoxes.Where(chk => chk.Checked).Select(chk => chk.Text).ToList();
                        cmd.Parameters.AddWithValue("@Tests", string.Join(", ", selectedTests));
                        cmd.Parameters.AddWithValue("@TotalCharges", int.Parse(txtTotalCharges.Text));
                        cmd.Parameters.AddWithValue("@Discount", int.Parse(txtDiscount.Text));
                        cmd.Parameters.AddWithValue("@VisitCharges", int.Parse(txtVisitingCharges.Text));
                        cmd.Parameters.AddWithValue("@PaidAmount", int.Parse(txtPaidAmount.Text));
                        cmd.Parameters.AddWithValue("@Balance", int.Parse(txtBalance.Text));

                        cmd.Parameters.AddWithValue("@Visit1", dtpVisit1.Value.Date);
                        cmd.Parameters.AddWithValue("@Visit2", dtpVisit2.Value.Date);

                        string visit1Time = $"{numericUpDown1.Value}:{comboBox1.Text}";
                        string visit2Time = $"{numericUpDown2.Value}:{comboBox2.Text}";
                        cmd.Parameters.AddWithValue("@Visit1Time", visit1Time);
                        cmd.Parameters.AddWithValue("@Visit2Time", visit2Time);

                        cmd.Parameters.AddWithValue("@PaidDate", dtpPaidDate.Value.Date);
                        cmd.Parameters.AddWithValue("@BalancePaidDate", dtpBalancePaidDate.Value.Date);
                        cmd.Parameters.AddWithValue("@PaymentMode", comboBox3.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Record added successfully!");
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding record: " + ex.Message);
            }
        }
        private void LoadAutoCompleteForTextBox2()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(str))
                {
                    conn.Open();
                    string query = "SELECT DISTINCT Name FROM patientdetails";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        AutoCompleteStringCollection autoCompleteCollection = new AutoCompleteStringCollection();
                        while (reader.Read())
                        {
                            autoCompleteCollection.Add(reader["Name"].ToString());
                        }

                        textBox2.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                        textBox2.AutoCompleteSource = AutoCompleteSource.CustomSource;
                        textBox2.AutoCompleteCustomSource = autoCompleteCollection;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading patient names: " + ex.Message);
            }
        }

        private void LoadAutoCompleteForTextBox3()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(str))
                {
                    conn.Open();
                    string query = "SELECT DISTINCT DoctorName FROM doctordetails";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        AutoCompleteStringCollection autoCompleteCollection = new AutoCompleteStringCollection();
                        while (reader.Read())
                        {
                            autoCompleteCollection.Add(reader["DoctorName"].ToString());
                        }

                        textBox3.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                        textBox3.AutoCompleteSource = AutoCompleteSource.CustomSource;
                        textBox3.AutoCompleteCustomSource = autoCompleteCollection;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading doctor names: " + ex.Message);
            }
        }


        private bool ValidateForm()
        {
           
            if (!int.TryParse(txtTotalCharges.Text, out _) || !int.TryParse(txtDiscount.Text, out _) || !int.TryParse(txtVisitingCharges.Text, out _) || !int.TryParse(txtPaidAmount.Text, out _) || !int.TryParse(txtBalance.Text, out _))
            {
                MessageBox.Show("Charges and amount fields must contain valid numbers.");
                return false;
            }

            if (int.Parse(txtPaidAmount.Text) > int.Parse(txtTotalCharges.Text))
            {
                MessageBox.Show("Paid amount cannot exceed total charges.");
                return false;
            }

            if (comboBox3.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a payment mode.");
                return false;
            }

            if (dtpPaidDate.Value > DateTime.Today || dtpBalancePaidDate.Value > DateTime.Today)
            {
                MessageBox.Show("Payment dates cannot be in the future.");
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            
            textBox2.Clear();
            textBox3.Clear();
            txtTotalCharges.Clear();
            txtDiscount.Clear();
            txtVisitingCharges.Clear();
            txtPaidAmount.Clear();
            txtBalance.Clear();
            listBoxSelectedTests.Items.Clear();
            foreach (var chk in testCheckBoxes) chk.Checked = false;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            about ab = new about();

            // Show the Test form
            ab.Show();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            PatientDBcs pat = new PatientDBcs();

            // Show the Test form
            pat.Show();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            DoctorDB doc = new DoctorDB();

            // Show the Test form
            doc.Show();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Test t = new Test();

            // Show the Test form
            t.Show();

        }

        private void button8_Click(object sender, EventArgs e)
        {
            Patient p = new Patient();

            // Show the Test form
            p.Show();

        }

        private void button9_Click(object sender, EventArgs e)
        {
            Doctor d = new Doctor();

            // Show the Test form
            d.Show();

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
      
        private void dateTimePicker4_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            Report d = new Report();

            // Show the Test form
            d.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Bill billForm = new Bill(); // ✅ Create an instance of Bill form
            billForm.Show();
        }
    }
}
