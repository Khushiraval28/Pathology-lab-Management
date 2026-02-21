using System.Drawing;
using System.Windows.Forms;

namespace Home_Page
{
    partial class about
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(about));
            this.label2 = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.logo = new System.Windows.Forms.PictureBox();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblFacilities = new System.Windows.Forms.Label();
            this.lblContact = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(184, 297);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Since 1988";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.LightSeaGreen;
            this.lblWelcome.Location = new System.Drawing.Point(349, 9);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(158, 31);
            this.lblWelcome.TabIndex = 60;
            this.lblWelcome.Text = "Welcome To";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Bookman Old Style", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Tomato;
            this.lblTitle.Location = new System.Drawing.Point(253, 35);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(429, 38);
            this.lblTitle.TabIndex = 61;
            this.lblTitle.Text = "Shree Diagnostic Centre";
            // 
            // logo
            // 
            this.logo.Image = ((System.Drawing.Image)(resources.GetObject("logo.Image")));
            this.logo.Location = new System.Drawing.Point(54, 94);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(200, 200);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.logo.TabIndex = 62;
            this.logo.TabStop = false;
            // 
            // lblInfo
            // 
            this.lblInfo.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfo.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblInfo.Location = new System.Drawing.Point(291, 94);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(550, 200);
            this.lblInfo.TabIndex = 63;
            this.lblInfo.Text = resources.GetString("lblInfo.Text");
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFacilities
            // 
            this.lblFacilities.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblFacilities.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblFacilities.Location = new System.Drawing.Point(291, 315);
            this.lblFacilities.Name = "lblFacilities";
            this.lblFacilities.Size = new System.Drawing.Size(481, 150);
            this.lblFacilities.TabIndex = 64;
            this.lblFacilities.Text = resources.GetString("lblFacilities.Text");
            this.lblFacilities.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblContact
            // 
            this.lblContact.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblContact.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblContact.Location = new System.Drawing.Point(24, 351);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(246, 100);
            this.lblContact.TabIndex = 65;
            this.lblContact.Text = "Contact: Kaushal Y. Raval, M.Sc., D.M.L.T.\nAddress: 9/B-104 Samruddhi C.H.S., S. " +
    "V. Road, Near Cinemax,\nGoregaon (West), Mumbai 400 062.\nTel: 28734155 | Mobile: " +
    "9324434155";
            this.lblContact.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblContact.Click += new System.EventHandler(this.lblContact_Click);
            // 
            // about
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.logo);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblFacilities);
            this.Controls.Add(this.lblContact);
            this.Name = "about";
            this.Text = "Welcome to Shree Diagnostic Centre";
            this.Load += new System.EventHandler(this.about_Load);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

            }
     

        #endregion
        private System.Windows.Forms.Label label2;
        private Label lblWelcome;
        private Label lblTitle;
        private PictureBox logo;
        private Label lblInfo;
        private Label lblFacilities;
        private Label lblContact;
    }
}