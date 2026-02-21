namespace Home_Page
{
    partial class Bill
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnBill;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

               private void InitializeComponent()
            {
                this.dataGridView1 = new System.Windows.Forms.DataGridView();
                ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
                this.SuspendLayout();

                // 
                // dataGridView1
                // 
                this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
                this.dataGridView1.BackgroundColor = System.Drawing.Color.Teal;
                this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                this.dataGridView1.Location = new System.Drawing.Point(12, 12);
                this.dataGridView1.Name = "dataGridView1";
                this.dataGridView1.Size = new System.Drawing.Size(760, 400);
                this.dataGridView1.TabIndex = 0;

                // 
                // btnBill
                // 
                this.btnBill = new System.Windows.Forms.Button();
                this.btnBill.BackColor = System.Drawing.Color.DarkCyan;
                this.btnBill.ForeColor = System.Drawing.Color.White;
                this.btnBill.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
                this.btnBill.Location = new System.Drawing.Point(320, 430);
                this.btnBill.Name = "btnBill";
                this.btnBill.Size = new System.Drawing.Size(150, 40);
                this.btnBill.TabIndex = 1;
                this.btnBill.Text = "Generate Bill";
                this.btnBill.UseVisualStyleBackColor = false;
                this.btnBill.Click += new System.EventHandler(this.btnBill_Click);
                this.Controls.Add(this.btnBill);


                // 
                // Form1
                // 
                this.ClientSize = new System.Drawing.Size(784, 561);
                this.Controls.Add(this.dataGridView1);
                this.Name = "Form1";
                this.Load += new System.EventHandler(this.Bill_Load); // Call data loading method on form load
                ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
                this.ResumeLayout(false);
            }
        }
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
   

        #endregion
 