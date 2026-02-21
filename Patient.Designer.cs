using System;
using System.Windows.Forms;

namespace Home_Page
{
    partial class Patient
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Patient));
            this.emailtxt = new System.Windows.Forms.TextBox();
            this.contacttxt = new System.Windows.Forms.TextBox();
            this.agetxt = new System.Windows.Forms.TextBox();
            this.addresstxt = new System.Windows.Forms.TextBox();
            this.locationtxt = new System.Windows.Forms.TextBox();
            this.maleRadioButton = new System.Windows.Forms.RadioButton();
            this.femaleRadioButton = new System.Windows.Forms.RadioButton();
            this.gendrerb3 = new System.Windows.Forms.RadioButton();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.sendMessageCheckBox = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.errorLabelName = new System.Windows.Forms.Label();
            this.errorLabelAge = new System.Windows.Forms.Label();
            this.errorLabelContact = new System.Windows.Forms.Label();
            this.genderErrorLabel = new System.Windows.Forms.Label();
            this.errorLabelAddress = new System.Windows.Forms.Label();
            this.errorLabelLocation = new System.Windows.Forms.Label();
            this.errorLabelEmail = new System.Windows.Forms.Label();
            this.nametxt = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.birthdaydtp = new System.Windows.Forms.DateTimePicker();
            this.birthDateErrorLabel1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // emailtxt
            // 
            this.emailtxt.Location = new System.Drawing.Point(224, 320);
            this.emailtxt.Name = "emailtxt";
            this.emailtxt.Size = new System.Drawing.Size(100, 20);
            this.emailtxt.TabIndex = 1;
            // 
            // contacttxt
            // 
            this.contacttxt.Location = new System.Drawing.Point(223, 359);
            this.contacttxt.Name = "contacttxt";
            this.contacttxt.Size = new System.Drawing.Size(100, 20);
            this.contacttxt.TabIndex = 2;
            // 
            // agetxt
            // 
            this.agetxt.Location = new System.Drawing.Point(222, 399);
            this.agetxt.Name = "agetxt";
            this.agetxt.Size = new System.Drawing.Size(100, 20);
            this.agetxt.TabIndex = 3;
            // 
            // addresstxt
            // 
            this.addresstxt.Location = new System.Drawing.Point(222, 435);
            this.addresstxt.Name = "addresstxt";
            this.addresstxt.Size = new System.Drawing.Size(100, 20);
            this.addresstxt.TabIndex = 4;
            // 
            // locationtxt
            // 
            this.locationtxt.Location = new System.Drawing.Point(222, 472);
            this.locationtxt.Name = "locationtxt";
            this.locationtxt.Size = new System.Drawing.Size(100, 20);
            this.locationtxt.TabIndex = 5;
            // 
            // maleRadioButton
            // 
            this.maleRadioButton.AutoSize = true;
            this.maleRadioButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maleRadioButton.Location = new System.Drawing.Point(218, 239);
            this.maleRadioButton.Name = "maleRadioButton";
            this.maleRadioButton.Size = new System.Drawing.Size(55, 21);
            this.maleRadioButton.TabIndex = 7;
            this.maleRadioButton.TabStop = true;
            this.maleRadioButton.Text = "Male";
            this.maleRadioButton.UseVisualStyleBackColor = true;
            // 
            // femaleRadioButton
            // 
            this.femaleRadioButton.AutoSize = true;
            this.femaleRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.femaleRadioButton.Location = new System.Drawing.Point(279, 240);
            this.femaleRadioButton.Name = "femaleRadioButton";
            this.femaleRadioButton.Size = new System.Drawing.Size(71, 20);
            this.femaleRadioButton.TabIndex = 8;
            this.femaleRadioButton.TabStop = true;
            this.femaleRadioButton.Text = "Female";
            this.femaleRadioButton.UseVisualStyleBackColor = true;
            // 
            // gendrerb3
            // 
            this.gendrerb3.AutoSize = true;
            this.gendrerb3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gendrerb3.Location = new System.Drawing.Point(361, 240);
            this.gendrerb3.Name = "gendrerb3";
            this.gendrerb3.Size = new System.Drawing.Size(59, 21);
            this.gendrerb3.TabIndex = 9;
            this.gendrerb3.TabStop = true;
            this.gendrerb3.Text = "Other";
            this.gendrerb3.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(469, 564);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 10;
            this.button3.Text = "Cancle";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(658, 564);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 23);
            this.button4.TabIndex = 11;
            this.button4.Text = "Save";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // sendMessageCheckBox
            // 
            this.sendMessageCheckBox.AutoSize = true;
            this.sendMessageCheckBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sendMessageCheckBox.Location = new System.Drawing.Point(292, 519);
            this.sendMessageCheckBox.Name = "sendMessageCheckBox";
            this.sendMessageCheckBox.Size = new System.Drawing.Size(113, 21);
            this.sendMessageCheckBox.TabIndex = 12;
            this.sendMessageCheckBox.Text = "Send Message";
            this.sendMessageCheckBox.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(84, 202);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 17);
            this.label1.TabIndex = 13;
            this.label1.Text = "Full Name :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(98, 242);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 17);
            this.label3.TabIndex = 15;
            this.label3.Text = "Gender :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(95, 320);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 17);
            this.label4.TabIndex = 16;
            this.label4.Text = "Email id :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(75, 362);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 17);
            this.label5.TabIndex = 17;
            this.label5.Text = "Contact No :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(116, 403);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(38, 17);
            this.label6.TabIndex = 18;
            this.label6.Text = "Age :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(25, 439);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(129, 17);
            this.label7.TabIndex = 19;
            this.label7.Text = "Permanent Address :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(90, 475);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(64, 17);
            this.label8.TabIndex = 20;
            this.label8.Text = "Location :";
            // 
            // errorLabelName
            // 
            this.errorLabelName.AutoSize = true;
            this.errorLabelName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorLabelName.ForeColor = System.Drawing.Color.Red;
            this.errorLabelName.Location = new System.Drawing.Point(564, 203);
            this.errorLabelName.Name = "errorLabelName";
            this.errorLabelName.Size = new System.Drawing.Size(0, 17);
            this.errorLabelName.TabIndex = 21;
            // 
            // errorLabelAge
            // 
            this.errorLabelAge.AutoSize = true;
            this.errorLabelAge.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorLabelAge.ForeColor = System.Drawing.Color.Red;
            this.errorLabelAge.Location = new System.Drawing.Point(564, 397);
            this.errorLabelAge.Name = "errorLabelAge";
            this.errorLabelAge.Size = new System.Drawing.Size(0, 17);
            this.errorLabelAge.TabIndex = 22;
            // 
            // errorLabelContact
            // 
            this.errorLabelContact.AutoSize = true;
            this.errorLabelContact.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorLabelContact.ForeColor = System.Drawing.Color.Red;
            this.errorLabelContact.Location = new System.Drawing.Point(564, 359);
            this.errorLabelContact.Name = "errorLabelContact";
            this.errorLabelContact.Size = new System.Drawing.Size(0, 17);
            this.errorLabelContact.TabIndex = 23;
            // 
            // genderErrorLabel
            // 
            this.genderErrorLabel.AutoSize = true;
            this.genderErrorLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.genderErrorLabel.ForeColor = System.Drawing.Color.LightGray;
            this.genderErrorLabel.Location = new System.Drawing.Point(564, 244);
            this.genderErrorLabel.Name = "genderErrorLabel";
            this.genderErrorLabel.Size = new System.Drawing.Size(11, 17);
            this.genderErrorLabel.TabIndex = 24;
            this.genderErrorLabel.Text = "l";
            // 
            // errorLabelAddress
            // 
            this.errorLabelAddress.AutoSize = true;
            this.errorLabelAddress.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorLabelAddress.ForeColor = System.Drawing.Color.Red;
            this.errorLabelAddress.Location = new System.Drawing.Point(564, 435);
            this.errorLabelAddress.Name = "errorLabelAddress";
            this.errorLabelAddress.Size = new System.Drawing.Size(0, 17);
            this.errorLabelAddress.TabIndex = 25;
            // 
            // errorLabelLocation
            // 
            this.errorLabelLocation.AutoSize = true;
            this.errorLabelLocation.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorLabelLocation.ForeColor = System.Drawing.Color.Red;
            this.errorLabelLocation.Location = new System.Drawing.Point(564, 471);
            this.errorLabelLocation.Name = "errorLabelLocation";
            this.errorLabelLocation.Size = new System.Drawing.Size(0, 17);
            this.errorLabelLocation.TabIndex = 26;
            // 
            // errorLabelEmail
            // 
            this.errorLabelEmail.AutoSize = true;
            this.errorLabelEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorLabelEmail.ForeColor = System.Drawing.Color.Red;
            this.errorLabelEmail.Location = new System.Drawing.Point(564, 323);
            this.errorLabelEmail.Name = "errorLabelEmail";
            this.errorLabelEmail.Size = new System.Drawing.Size(0, 17);
            this.errorLabelEmail.TabIndex = 27;
            // 
            // nametxt
            // 
            this.nametxt.Location = new System.Drawing.Point(222, 200);
            this.nametxt.Name = "nametxt";
            this.nametxt.Size = new System.Drawing.Size(100, 20);
            this.nametxt.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(898, 89);
            this.pictureBox1.TabIndex = 29;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Rockwell", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(22, 117);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 32);
            this.label2.TabIndex = 30;
            this.label2.Text = "Patient";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Mongolian Baiti", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Teal;
            this.label9.Location = new System.Drawing.Point(124, 119);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(95, 30);
            this.label9.TabIndex = 31;
            this.label9.Text = "Details";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(68, 283);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(88, 17);
            this.label10.TabIndex = 32;
            this.label10.Text = "Date of Birth :";
            // 
            // birthdaydtp
            // 
            this.birthdaydtp.CustomFormat = "dd-MM-yyyy";
            this.birthdaydtp.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.birthdaydtp.Location = new System.Drawing.Point(224, 283);
            this.birthdaydtp.MaxDate = new System.DateTime(2025, 3, 29, 0, 0, 0, 0);
            this.birthdaydtp.Name = "birthdaydtp";
            this.birthdaydtp.Size = new System.Drawing.Size(200, 20);
            this.birthdaydtp.TabIndex = 33;
            this.birthdaydtp.Value = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            this.birthdaydtp.ValueChanged += new System.EventHandler(this.birthdaydtp_ValueChanged);
            // 
            // birthDateErrorLabel1
            // 
            this.birthDateErrorLabel1.AutoSize = true;
            this.birthDateErrorLabel1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.birthDateErrorLabel1.ForeColor = System.Drawing.Color.LightGray;
            this.birthDateErrorLabel1.Location = new System.Drawing.Point(564, 283);
            this.birthDateErrorLabel1.Name = "birthDateErrorLabel1";
            this.birthDateErrorLabel1.Size = new System.Drawing.Size(11, 17);
            this.birthDateErrorLabel1.TabIndex = 34;
            this.birthDateErrorLabel1.Text = "l";
            // 
            // Patient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(897, 601);
            this.Controls.Add(this.birthDateErrorLabel1);
            this.Controls.Add(this.birthdaydtp);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.errorLabelEmail);
            this.Controls.Add(this.errorLabelLocation);
            this.Controls.Add(this.errorLabelAddress);
            this.Controls.Add(this.genderErrorLabel);
            this.Controls.Add(this.errorLabelContact);
            this.Controls.Add(this.errorLabelAge);
            this.Controls.Add(this.errorLabelName);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.sendMessageCheckBox);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.gendrerb3);
            this.Controls.Add(this.femaleRadioButton);
            this.Controls.Add(this.maleRadioButton);
            this.Controls.Add(this.locationtxt);
            this.Controls.Add(this.addresstxt);
            this.Controls.Add(this.agetxt);
            this.Controls.Add(this.contacttxt);
            this.Controls.Add(this.emailtxt);
            this.Controls.Add(this.nametxt);
            this.Name = "Patient";
            this.Text = "Patient";
            this.Load += new System.EventHandler(this.Patient_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void Patient_Load(object sender, EventArgs e)
        {
            
        }

        #endregion
        private System.Windows.Forms.TextBox emailtxt;
        private System.Windows.Forms.TextBox contacttxt;
        private System.Windows.Forms.TextBox agetxt;
        private System.Windows.Forms.TextBox addresstxt;
        private System.Windows.Forms.TextBox locationtxt;
        private System.Windows.Forms.RadioButton maleRadioButton;
        private System.Windows.Forms.RadioButton femaleRadioButton;
        private System.Windows.Forms.RadioButton gendrerb3;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.CheckBox sendMessageCheckBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label errorLabelName;
        private System.Windows.Forms.Label errorLabelAge;
        private System.Windows.Forms.Label errorLabelContact;
        private System.Windows.Forms.Label genderErrorLabel;
        private System.Windows.Forms.Label errorLabelAddress;
        private System.Windows.Forms.Label errorLabelLocation;
        private System.Windows.Forms.Label errorLabelEmail;
        private System.Windows.Forms.TextBox nametxt;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DateTimePicker birthdaydtp;
        private System.Windows.Forms.Label birthDateErrorLabel1;
    }
}