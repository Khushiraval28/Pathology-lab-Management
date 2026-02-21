using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace Home_Page
{
    public partial class Bill : Form
    {
        private string connectionString = "server=localhost;database=lab;uid=root;";
        public Bill()
        {
            InitializeComponent();
            LoadPatientData();
        }
        private void btnBill_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                string selectedPatientName = dataGridView1.SelectedRows[0].Cells["PatientName"].Value.ToString();

                // ✅ Pass `this` (Bill form) as a reference
                BillingForm billingForm = new BillingForm(selectedPatientName, this);
                billingForm.Show();
            }
            else
            {
                MessageBox.Show("Please select a patient first.");
            }
        }


        public void RefreshPatientData()
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "SELECT PatientName, DoctorName, TotalCharges, Discount, PaidAmount, Balance FROM medical_records";
                        MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt; // ✅ Fix: Updates DataGridView instantly
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error refreshing patient data: " + ex.Message);
                }
            }

            private void LoadPatientData()
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "SELECT PatientName, DoctorName, TotalCharges, Discount, PaidAmount, Balance FROM medical_records";
                        MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading patient data: " + ex.Message);
                }
            }

        
    

    private void Bill_Load(object sender, EventArgs e)
        {
    LoadPatientData();
}
    }
}
