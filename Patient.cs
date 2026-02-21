using MySql.Data.MySqlClient;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Home_Page
{
    public partial class Patient : Form
    {
        private string connectionString = "server=localhost; uid=root; database=lab";
        private int? patientId = null; // Null means adding a new patient

        // ✅ Constructor for Adding a New Patient
        public Patient()
        {
            InitializeComponent();
            button4.Click += new EventHandler(button4_Click);
            ClearErrorLabels();
        }

        // ✅ Constructor for Editing an Existing Patient
        public Patient(int id, string name, string gender, string birthDate, string address, string location, string email, int age, string contact, bool sendMessage)
        {
            InitializeComponent();
            patientId = id;
            button4.Click += new EventHandler(button4_Click);
            ClearErrorLabels();

            // Prefill fields
            nametxt.Text = name;
            birthdaydtp.Value = DateTime.Parse(birthDate);
            addresstxt.Text = address;
            locationtxt.Text = location;
            emailtxt.Text = email;
            agetxt.Text = age.ToString();
            contacttxt.Text = contact;
            sendMessageCheckBox.Checked = sendMessage;

            // Set gender radio button
            if (gender == "Male") maleRadioButton.Checked = true;
            else if (gender == "Female") femaleRadioButton.Checked = true;
            else gendrerb3.Checked = true;

            button4.Text = "Update"; // Change button text
        }

        // ✅ Button Click Event Handler (Insert or Update)
        private void button4_Click(object sender, EventArgs e)
        {
            button4.Enabled = false; // Prevent multiple clicks
            ClearErrorLabels(); // Reset previous errors

            string name = nametxt.Text.Trim();
            string gender = maleRadioButton.Checked ? "Male" : femaleRadioButton.Checked ? "Female" : "Other";
            string birthDate = birthdaydtp.Value.ToString("yyyy-MM-dd");
            string address = addresstxt.Text.Trim();
            string location = locationtxt.Text.Trim();
            string email = emailtxt.Text.Trim();
            string contact = contacttxt.Text.Trim();
            bool sendMessage = sendMessageCheckBox.Checked;
            int age = 0;

            // ✅ Validate Inputs
            if (!ValidateFields(name, email, address, location, contact, birthdaydtp.Value, out age))
            {
                button4.Enabled = true;
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.Connection = conn;

                    if (!patientId.HasValue) // ✅ INSERT NEW RECORD (ID auto-generated)
                    {
                        cmd.CommandText = "INSERT INTO patientdetails (Name, Gender, DateOfBirth, Address, Location, EmailID, Age, ContactNo, SendMessage) " +
                                          "VALUES (@Name, @Gender, @DateOfBirth, @Address, @Location, @EmailID, @Age, @ContactNo, @SendMessage)";
                    }
                    else // ✅ UPDATE EXISTING RECORD
                    {
                        cmd.CommandText = "UPDATE patientdetails SET Name=@Name, Gender=@Gender, DateOfBirth=@DateOfBirth, " +
                                          "Address=@Address, Location=@Location, EmailID=@EmailID, Age=@Age, ContactNo=@ContactNo, SendMessage=@SendMessage " +
                                          "WHERE PatientID=@PatientId";
                        cmd.Parameters.AddWithValue("@PatientId", patientId.Value);
                    }

                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@DateOfBirth", birthDate);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.Parameters.AddWithValue("@Location", location);
                    cmd.Parameters.AddWithValue("@EmailID", email);
                    cmd.Parameters.AddWithValue("@Age", age);
                    cmd.Parameters.AddWithValue("@ContactNo", contact);
                    cmd.Parameters.AddWithValue("@SendMessage", sendMessage ? "Yes" : "No");

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Patient record saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("No records were affected. Please try again.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    button4.Enabled = true; // Re-enable button after operation
                }
            }
        }

        // ✅ Input Validation Method
        private bool ValidateFields(string name, string email, string address, string location, string contact, DateTime birthDate, out int age)
        {
            bool isValid = true;
            age = 0;

            // ✅ Name Validation
            if (string.IsNullOrWhiteSpace(name) || !Regex.IsMatch(name, @"^[a-zA-Z\s]+$"))
            {
                errorLabelName.Text = "Invalid Name!";
                isValid = false;
            }

            // ✅ Email Validation
            if (!Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
            {
                errorLabelEmail.Text = "Invalid Email!";
                isValid = false;
            }

            // ✅ Address Validation
            if (string.IsNullOrWhiteSpace(address))
            {
                errorLabelAddress.Text = "Address required!";
                isValid = false;
            }

            // ✅ Location Validation
            if (location.Length > 30)
            {
                errorLabelLocation.Text = "Location too long!";
                isValid = false;
            }

            // ✅ Contact No Validation
            if (!(contact.Length == 8 || contact.Length == 10 || contact.Length == 12) || !contact.All(char.IsDigit))
            {
                errorLabelContact.Text = "Invalid Contact No!";
                isValid = false;
            }

            // ✅ Age Validation
            age = DateTime.Today.Year - birthDate.Year;
            if (birthDate > DateTime.Today.AddYears(-age)) age--;

            if (age < 0 || age > 120)
            {
                errorLabelAge.Text = "Invalid Age!";
                isValid = false;
            }

            return isValid;
        }

        private void birthdaydtp_ValueChanged(object sender, EventArgs e)
        {
            int age = DateTime.Today.Year - birthdaydtp.Value.Year;
            if (birthdaydtp.Value > DateTime.Today.AddYears(-age)) age--;
            agetxt.Text = age.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ✅ Clears all error messages
        private void ClearErrorLabels()
        {
            errorLabelName.Text = "";
            errorLabelEmail.Text = "";
            errorLabelAddress.Text = "";
            errorLabelLocation.Text = "";
            errorLabelContact.Text = "";
            errorLabelAge.Text = "";
        }
    }
}
