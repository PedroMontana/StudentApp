namespace StudentApp
{
    partial class AddEditStudentForm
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
            this.components = new System.ComponentModel.Container();
            this.txt_email = new System.Windows.Forms.TextBox();
            this.txt_lastName = new System.Windows.Forms.TextBox();
            this.txt_firstName = new System.Windows.Forms.TextBox();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.mtxt_phone = new System.Windows.Forms.MaskedTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbl_title = new System.Windows.Forms.Label();
            this.gb_gender = new System.Windows.Forms.GroupBox();
            this.rb_female = new System.Windows.Forms.RadioButton();
            this.rb_male = new System.Windows.Forms.RadioButton();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.pb_studentPicture = new System.Windows.Forms.PictureBox();
            this.dtp_dateOfBirth = new System.Windows.Forms.DateTimePicker();
            this.gb_gender.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_studentPicture)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_email
            // 
            this.txt_email.BackColor = System.Drawing.SystemColors.Window;
            this.txt_email.ForeColor = System.Drawing.SystemColors.ControlText;
            this.txt_email.Location = new System.Drawing.Point(176, 406);
            this.txt_email.Name = "txt_email";
            this.txt_email.Size = new System.Drawing.Size(178, 26);
            this.txt_email.TabIndex = 4;
            this.txt_email.Validating += new System.ComponentModel.CancelEventHandler(this.txt_email_Validating);
            // 
            // txt_lastName
            // 
            this.txt_lastName.BackColor = System.Drawing.SystemColors.Window;
            this.txt_lastName.ForeColor = System.Drawing.SystemColors.ControlText;
            this.txt_lastName.Location = new System.Drawing.Point(176, 244);
            this.txt_lastName.Name = "txt_lastName";
            this.txt_lastName.Size = new System.Drawing.Size(178, 26);
            this.txt_lastName.TabIndex = 1;
            this.txt_lastName.Validating += new System.ComponentModel.CancelEventHandler(this.txt_lastName_Validating);
            // 
            // txt_firstName
            // 
            this.txt_firstName.BackColor = System.Drawing.SystemColors.Window;
            this.txt_firstName.ForeColor = System.Drawing.SystemColors.ControlText;
            this.txt_firstName.Location = new System.Drawing.Point(176, 190);
            this.txt_firstName.Name = "txt_firstName";
            this.txt_firstName.Size = new System.Drawing.Size(178, 26);
            this.txt_firstName.TabIndex = 0;
            this.txt_firstName.Validating += new System.ComponentModel.CancelEventHandler(this.txt_firstName_Validating);
            // 
            // btn_cancel
            // 
            this.btn_cancel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btn_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cancel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_cancel.Location = new System.Drawing.Point(532, 424);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(84, 37);
            this.btn_cancel.TabIndex = 7;
            this.btn_cancel.Text = "Cancel";
            this.btn_cancel.UseVisualStyleBackColor = false;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_save.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_save.Location = new System.Drawing.Point(412, 424);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(84, 37);
            this.btn_save.TabIndex = 6;
            this.btn_save.Text = "Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.SystemColors.Window;
            this.label9.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label9.Location = new System.Drawing.Point(111, 409);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(48, 20);
            this.label9.TabIndex = 113;
            this.label9.Text = "Email";
            // 
            // mtxt_phone
            // 
            this.mtxt_phone.BackColor = System.Drawing.SystemColors.Window;
            this.mtxt_phone.BeepOnError = true;
            this.mtxt_phone.ForeColor = System.Drawing.SystemColors.ControlText;
            this.mtxt_phone.Location = new System.Drawing.Point(176, 352);
            this.mtxt_phone.Mask = "000-0000";
            this.mtxt_phone.Name = "mtxt_phone";
            this.mtxt_phone.Size = new System.Drawing.Size(178, 26);
            this.mtxt_phone.TabIndex = 3;
            this.mtxt_phone.Validating += new System.ComponentModel.CancelEventHandler(this.mtxt_phone_Validating);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.SystemColors.Window;
            this.label8.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label8.Location = new System.Drawing.Point(104, 355);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(55, 20);
            this.label8.TabIndex = 112;
            this.label8.Text = "Phone";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.SystemColors.Window;
            this.label7.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label7.Location = new System.Drawing.Point(62, 301);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 20);
            this.label7.TabIndex = 111;
            this.label7.Text = "Date of birth";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.SystemColors.Window;
            this.label6.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label6.Location = new System.Drawing.Point(73, 247);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(86, 20);
            this.label6.TabIndex = 108;
            this.label6.Text = "Last Name";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.Window;
            this.label5.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label5.Location = new System.Drawing.Point(73, 193);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(86, 20);
            this.label5.TabIndex = 105;
            this.label5.Text = "First Name";
            // 
            // lbl_title
            // 
            this.lbl_title.AutoSize = true;
            this.lbl_title.BackColor = System.Drawing.SystemColors.Window;
            this.lbl_title.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_title.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lbl_title.Location = new System.Drawing.Point(69, 47);
            this.lbl_title.Name = "lbl_title";
            this.lbl_title.Size = new System.Drawing.Size(250, 46);
            this.lbl_title.TabIndex = 114;
            this.lbl_title.Text = "Add Student";
            // 
            // gb_gender
            // 
            this.gb_gender.Controls.Add(this.rb_female);
            this.gb_gender.Controls.Add(this.rb_male);
            this.gb_gender.ForeColor = System.Drawing.SystemColors.ControlText;
            this.gb_gender.Location = new System.Drawing.Point(412, 264);
            this.gb_gender.Name = "gb_gender";
            this.gb_gender.Size = new System.Drawing.Size(226, 94);
            this.gb_gender.TabIndex = 5;
            this.gb_gender.TabStop = false;
            this.gb_gender.Text = "Gender";
            // 
            // rb_female
            // 
            this.rb_female.AutoSize = true;
            this.rb_female.Location = new System.Drawing.Point(114, 48);
            this.rb_female.Name = "rb_female";
            this.rb_female.Size = new System.Drawing.Size(87, 24);
            this.rb_female.TabIndex = 1;
            this.rb_female.Text = "Female";
            this.rb_female.UseVisualStyleBackColor = true;
            this.rb_female.CheckedChanged += new System.EventHandler(this.rb_female_CheckedChanged);
            // 
            // rb_male
            // 
            this.rb_male.AutoSize = true;
            this.rb_male.Checked = true;
            this.rb_male.Location = new System.Drawing.Point(29, 48);
            this.rb_male.Name = "rb_male";
            this.rb_male.Size = new System.Drawing.Size(68, 24);
            this.rb_male.TabIndex = 0;
            this.rb_male.TabStop = true;
            this.rb_male.Text = "Male";
            this.rb_male.UseVisualStyleBackColor = true;
            this.rb_male.CheckedChanged += new System.EventHandler(this.rb_male_CheckedChanged);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // pb_studentPicture
            // 
            this.pb_studentPicture.Image = global::StudentApp.Properties.Resources.admin;
            this.pb_studentPicture.Location = new System.Drawing.Point(412, 126);
            this.pb_studentPicture.Name = "pb_studentPicture";
            this.pb_studentPicture.Size = new System.Drawing.Size(72, 72);
            this.pb_studentPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pb_studentPicture.TabIndex = 118;
            this.pb_studentPicture.TabStop = false;
            // 
            // dtp_dateOfBirth
            // 
            this.dtp_dateOfBirth.Checked = false;
            this.dtp_dateOfBirth.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_dateOfBirth.Location = new System.Drawing.Point(176, 294);
            this.dtp_dateOfBirth.Name = "dtp_dateOfBirth";
            this.dtp_dateOfBirth.ShowCheckBox = true;
            this.dtp_dateOfBirth.Size = new System.Drawing.Size(178, 26);
            this.dtp_dateOfBirth.TabIndex = 2;
            this.dtp_dateOfBirth.Value = new System.DateTime(2018, 2, 28, 0, 0, 0, 0);
            this.dtp_dateOfBirth.Validating += new System.ComponentModel.CancelEventHandler(this.dtp_dateOfBirth_Validating);
            // 
            // AddEditStudentForm
            // 
            this.AcceptButton = this.btn_cancel;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(666, 491);
            this.Controls.Add(this.dtp_dateOfBirth);
            this.Controls.Add(this.pb_studentPicture);
            this.Controls.Add(this.gb_gender);
            this.Controls.Add(this.txt_email);
            this.Controls.Add(this.txt_lastName);
            this.Controls.Add(this.txt_firstName);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.btn_save);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.mtxt_phone);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lbl_title);
            this.Name = "AddEditStudentForm";
            this.Text = "Edit";
            this.Load += new System.EventHandler(this.AddEditStudentForm_Load);
            this.gb_gender.ResumeLayout(false);
            this.gb_gender.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_studentPicture)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_email;
        private System.Windows.Forms.TextBox txt_lastName;
        private System.Windows.Forms.TextBox txt_firstName;
        private System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.MaskedTextBox mtxt_phone;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbl_title;
        private System.Windows.Forms.GroupBox gb_gender;
        private System.Windows.Forms.RadioButton rb_female;
        private System.Windows.Forms.RadioButton rb_male;
        private System.Windows.Forms.PictureBox pb_studentPicture;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.DateTimePicker dtp_dateOfBirth;
    }
}