using MySql.Data.MySqlClient;
using System;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Home_Page
{
    public partial class Doctor : Form
    {
        private string connectionString = "server=localhost; uid=root; database=lab";
        private int? doctorId = null; // Null means adding a new doctor

        // ✅ Constructor for Adding a New Doctor
        public Doctor()
        {
            InitializeComponent();
            button1.Click += new EventHandler(button1_Click);
        }

        // ✅ Constructor for Editing an Existing Doctor
        public Doctor(int id, string name, string qualification, string commission, string email, string mobile, string address)
        {
            InitializeComponent();
            doctorId = id;
            button1.Click += new EventHandler(button1_Click);

            // Prefill fields
            textBox1.Text = name;
            textBox3.Text = qualification;
            textBox2.Text = commission;
            textBox4.Text = email;
            textBox5.Text = mobile;
            textBox6.Text = address;

            button1.Text = "Update"; // Change button text
        }

        // ✅ Button Click Event Handler (Insert or Update)
        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false; // Prevent multiple clicks

            string doctorName = textBox1.Text.Trim();
            string qualification = textBox3.Text.Trim();
            string commissionText = textBox2.Text.Trim();
            string email = textBox4.Text.Trim();
            string mobile = textBox5.Text.Trim();
            string address = textBox6.Text.Trim();

            // ✅ Validate Inputs
            if (!ValidateFields(doctorName, qualification, commissionText, email, mobile, address))
            {
                button1.Enabled = true;
                return;
            }

            if (!decimal.TryParse(commissionText, out decimal commission))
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

                    // ✅ Check if the doctor already exists
                    if (!doctorId.HasValue)
                    {
                        cmd.CommandText = "SELECT COUNT(*) FROM doctordetails WHERE DoctorName=@DoctorName AND EmailID=@EmailID AND MobileNo=@MobileNo";
                        cmd.Parameters.AddWithValue("@DoctorName", doctorName);
                        cmd.Parameters.AddWithValue("@EmailID", email);
                        cmd.Parameters.AddWithValue("@MobileNo", mobile);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        cmd.Parameters.Clear(); // Clear parameters before reusing

                        if (count > 0)
                        {
                            button1.Enabled = true; // Re-enable button silently
                            return; // ❌ Do nothing (No popup message)
                        }
                    }

                    if (doctorId.HasValue)  // ✅ Update Existing Record
                    {
                        cmd.CommandText = "UPDATE doctordetails SET DoctorName=@DoctorName, Qualification=@Qualification, " +
                                          "Commission=@Commission, EmailID=@EmailID, MobileNo=@MobileNo, Address=@Address " +
                                          "WHERE DoctorId=@DoctorId";
                        cmd.Parameters.AddWithValue("@DoctorId", doctorId.Value);
                    }
                    else  // ✅ Insert a New Record
                    {
                        cmd.CommandText = "INSERT INTO doctordetails (DoctorName, Qualification, Commission, EmailID, MobileNo, Address) " +
                                          "VALUES (@DoctorName, @Qualification, @Commission, @EmailID, @MobileNo, @Address)";
                    }

                    cmd.Parameters.AddWithValue("@DoctorName", doctorName);
                    cmd.Parameters.AddWithValue("@Qualification", qualification);
                    cmd.Parameters.AddWithValue("@Commission", commission);
                    cmd.Parameters.AddWithValue("@EmailID", email);
                    cmd.Parameters.AddWithValue("@MobileNo", mobile);
                    cmd.Parameters.AddWithValue("@Address", address);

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

        // ✅ Input Validation Method
        // ✅ Input Validation Method
        private bool ValidateFields(string doctorName, string qualification, string commission, string email,
                                    string mobile, string address)
        {
            bool isValid = true;

            // ✅ Clear previous error messages
            lblDoctorNameError.Text = "";
            lblQualificationError.Text = "";
            lblCommissionError.Text = "";
            lblEmailError.Text = "";
            lblMobileError.Text = "";
            lblAddressError.Text = "";

            // ✅ Doctor Name Validation
            if (string.IsNullOrWhiteSpace(doctorName) || !Regex.IsMatch(doctorName, @"^[a-zA-Z\s]+$"))
            {
                lblDoctorNameError.Text = "Invalid name (Only letters allowed).";
                isValid = false;
            }

            // ✅ Qualification Validation
            if (string.IsNullOrWhiteSpace(qualification))
            {
                lblQualificationError.Text = "Qualification is required.";
                isValid = false;
            }

            // ✅ Commission Validation
            if (!decimal.TryParse(commission, out _))
            {
                lblCommissionError.Text = "Commission must be a number.";
                isValid = false;
            }

            // ✅ Email Validation
            if (!Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
            {
                lblEmailError.Text = "Invalid email format.";
                isValid = false;
            }

            // ✅ Mobile No Validation (8, 10, or 12 digits only)
            if (!(mobile.Length == 8 || mobile.Length == 10 || mobile.Length == 12) || !mobile.All(char.IsDigit))
            {
                lblMobileError.Text = "Invalid mobile number (Must be 8, 10, or 12 digits).";
                isValid = false;
            }

            // ✅ Address Validation
            if (string.IsNullOrWhiteSpace(address))
            {
                lblAddressError.Text = "Address is required.";
                isValid = false;
            }

            return isValid;
        }

        private void Doctor_Load(object sender, EventArgs e) { }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblCommissionError_Click(object sender, EventArgs e)
        {

        }

        private void lblEmailError_Click(object sender, EventArgs e)
        {

        }

        private void lblMobileError_Click(object sender, EventArgs e)
        {

        }

        private void lblAddressError_Click(object sender, EventArgs e)
        {

        }

        private void lblQualificationError_Click(object sender, EventArgs e)
        {

        }

        private void lblDoctorNameError_Click(object sender, EventArgs e)
        {

        }
    }
}
