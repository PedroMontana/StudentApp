namespace StudentApp
{
    partial class TabControlForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TabControlForm));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tab_home = new System.Windows.Forms.TabPage();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tab_addStudent = new System.Windows.Forms.TabPage();
            this.btn_addStudent = new System.Windows.Forms.Button();
            this.tab_findStudent = new System.Windows.Forms.TabPage();
            this.pb_searchStudent = new System.Windows.Forms.PictureBox();
            this.mtxt_idInput = new System.Windows.Forms.MaskedTextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.tab_students = new System.Windows.Forms.TabPage();
            this.cb_viewMode = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btn_deleteStudent = new System.Windows.Forms.Button();
            this.btn_editStudentInfo = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.col_ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_firstName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_lastName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_dateOfBirth = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_phone = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_email = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.LargeImages = new System.Windows.Forms.ImageList(this.components);
            this.SmallImages = new System.Windows.Forms.ImageList(this.components);
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabControl1.SuspendLayout();
            this.tab_home.SuspendLayout();
            this.tab_addStudent.SuspendLayout();
            this.tab_findStudent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_searchStudent)).BeginInit();
            this.tab_students.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tab_home);
            this.tabControl1.Controls.Add(this.tab_addStudent);
            this.tabControl1.Controls.Add(this.tab_findStudent);
            this.tabControl1.Controls.Add(this.tab_students);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.ImageList = this.imageList1;
            this.tabControl1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.ShowToolTips = true;
            this.tabControl1.Size = new System.Drawing.Size(1477, 541);
            this.tabControl1.TabIndex = 0;
            // 
            // tab_home
            // 
            this.tab_home.BackColor = System.Drawing.Color.SlateBlue;
            this.tab_home.Controls.Add(this.label2);
            this.tab_home.Controls.Add(this.label1);
            this.tab_home.ImageKey = "home.png";
            this.tab_home.Location = new System.Drawing.Point(4, 31);
            this.tab_home.Name = "tab_home";
            this.tab_home.Padding = new System.Windows.Forms.Padding(3);
            this.tab_home.Size = new System.Drawing.Size(1469, 506);
            this.tab_home.TabIndex = 0;
            this.tab_home.Text = "Home";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label2.Location = new System.Drawing.Point(101, 190);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(345, 240);
            this.label2.TabIndex = 2;
            this.label2.Text = "Exerience\r\nExcellence\r\nwith us.\r\n";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label1.Location = new System.Drawing.Point(101, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(196, 31);
            this.label1.TabIndex = 1;
            this.label1.Text = "Koko Academy";
            // 
            // tab_addStudent
            // 
            this.tab_addStudent.BackColor = System.Drawing.Color.SlateBlue;
            this.tab_addStudent.Controls.Add(this.btn_addStudent);
            this.tab_addStudent.ImageKey = "add.png";
            this.tab_addStudent.Location = new System.Drawing.Point(4, 31);
            this.tab_addStudent.Name = "tab_addStudent";
            this.tab_addStudent.Padding = new System.Windows.Forms.Padding(3);
            this.tab_addStudent.Size = new System.Drawing.Size(1469, 506);
            this.tab_addStudent.TabIndex = 1;
            this.tab_addStudent.Text = "Add Student";
            // 
            // btn_addStudent
            // 
            this.btn_addStudent.BackColor = System.Drawing.Color.Transparent;
            this.btn_addStudent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_addStudent.Location = new System.Drawing.Point(80, 102);
            this.btn_addStudent.Name = "btn_addStudent";
            this.btn_addStudent.Size = new System.Drawing.Size(150, 60);
            this.btn_addStudent.TabIndex = 6;
            this.btn_addStudent.Text = "Add Student";
            this.btn_addStudent.UseVisualStyleBackColor = false;
            this.btn_addStudent.Click += new System.EventHandler(this.btn_addStudent_Click);
            // 
            // tab_findStudent
            // 
            this.tab_findStudent.BackColor = System.Drawing.Color.SlateBlue;
            this.tab_findStudent.Controls.Add(this.pb_searchStudent);
            this.tab_findStudent.Controls.Add(this.mtxt_idInput);
            this.tab_findStudent.Controls.Add(this.label11);
            this.tab_findStudent.Controls.Add(this.label10);
            this.tab_findStudent.ImageKey = "search_10421481.png";
            this.tab_findStudent.Location = new System.Drawing.Point(4, 31);
            this.tab_findStudent.Name = "tab_findStudent";
            this.tab_findStudent.Size = new System.Drawing.Size(1469, 506);
            this.tab_findStudent.TabIndex = 2;
            this.tab_findStudent.Text = "Find Student";
            // 
            // pb_searchStudent
            // 
            this.pb_searchStudent.BackColor = System.Drawing.Color.White;
            this.pb_searchStudent.Image = global::StudentApp.Properties.Resources.icons8_search_50;
            this.pb_searchStudent.Location = new System.Drawing.Point(622, 191);
            this.pb_searchStudent.Name = "pb_searchStudent";
            this.pb_searchStudent.Size = new System.Drawing.Size(28, 28);
            this.pb_searchStudent.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_searchStudent.TabIndex = 104;
            this.pb_searchStudent.TabStop = false;
            this.pb_searchStudent.Click += new System.EventHandler(this.pb_searchStudent_Click);
            // 
            // mtxt_idInput
            // 
            this.mtxt_idInput.Location = new System.Drawing.Point(484, 191);
            this.mtxt_idInput.Mask = "00000";
            this.mtxt_idInput.Name = "mtxt_idInput";
            this.mtxt_idInput.Size = new System.Drawing.Size(133, 28);
            this.mtxt_idInput.TabIndex = 103;
            this.mtxt_idInput.ValidatingType = typeof(int);
            this.mtxt_idInput.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.mtxt_idInput_MaskInputRejected);
            this.mtxt_idInput.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.mtxt_idInput_KeyPress);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label11.Location = new System.Drawing.Point(336, 194);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(142, 22);
            this.label11.TabIndex = 102;
            this.label11.Text = "Enter Student ID";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label10.Location = new System.Drawing.Point(336, 78);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(257, 46);
            this.label10.TabIndex = 101;
            this.label10.Text = "Find Student";
            // 
            // tab_students
            // 
            this.tab_students.BackColor = System.Drawing.Color.SlateBlue;
            this.tab_students.Controls.Add(this.cb_viewMode);
            this.tab_students.Controls.Add(this.label4);
            this.tab_students.Controls.Add(this.btn_deleteStudent);
            this.tab_students.Controls.Add(this.btn_editStudentInfo);
            this.tab_students.Controls.Add(this.listView1);
            this.tab_students.ImageKey = "group.png";
            this.tab_students.Location = new System.Drawing.Point(4, 31);
            this.tab_students.Name = "tab_students";
            this.tab_students.Size = new System.Drawing.Size(1469, 506);
            this.tab_students.TabIndex = 3;
            this.tab_students.Text = "Students";
            this.tab_students.Enter += new System.EventHandler(this.tab_students_Enter);
            // 
            // cb_viewMode
            // 
            this.cb_viewMode.BackColor = System.Drawing.Color.SlateBlue;
            this.cb_viewMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_viewMode.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.cb_viewMode.FormattingEnabled = true;
            this.cb_viewMode.Items.AddRange(new object[] {
            "Details",
            "SmallIcon",
            "LargeIcon",
            "Tile",
            "List"});
            this.cb_viewMode.Location = new System.Drawing.Point(1034, 16);
            this.cb_viewMode.Name = "cb_viewMode";
            this.cb_viewMode.Size = new System.Drawing.Size(230, 30);
            this.cb_viewMode.TabIndex = 4;
            this.cb_viewMode.SelectedIndexChanged += new System.EventHandler(this.cb_viewMode_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(974, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 22);
            this.label4.TabIndex = 3;
            this.label4.Text = "View:";
            // 
            // btn_deleteStudent
            // 
            this.btn_deleteStudent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_deleteStudent.Image = global::StudentApp.Properties.Resources.icons8_delete_16;
            this.btn_deleteStudent.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_deleteStudent.Location = new System.Drawing.Point(646, 198);
            this.btn_deleteStudent.Name = "btn_deleteStudent";
            this.btn_deleteStudent.Size = new System.Drawing.Size(134, 53);
            this.btn_deleteStudent.TabIndex = 2;
            this.btn_deleteStudent.Text = "Delete";
            this.btn_deleteStudent.UseVisualStyleBackColor = true;
            this.btn_deleteStudent.Click += new System.EventHandler(this.btn_deleteStudent_Click);
            // 
            // btn_editStudentInfo
            // 
            this.btn_editStudentInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_editStudentInfo.Image = global::StudentApp.Properties.Resources.icons8_edit_16;
            this.btn_editStudentInfo.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_editStudentInfo.Location = new System.Drawing.Point(476, 198);
            this.btn_editStudentInfo.Name = "btn_editStudentInfo";
            this.btn_editStudentInfo.Size = new System.Drawing.Size(134, 53);
            this.btn_editStudentInfo.TabIndex = 1;
            this.btn_editStudentInfo.Text = "Edit";
            this.btn_editStudentInfo.UseVisualStyleBackColor = true;
            this.btn_editStudentInfo.Click += new System.EventHandler(this.btn_editStudentInfo_Click);
            // 
            // listView1
            // 
            this.listView1.BackColor = System.Drawing.Color.SlateBlue;
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_ID,
            this.col_firstName,
            this.col_lastName,
            this.col_dateOfBirth,
            this.col_phone,
            this.col_email});
            this.listView1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.listView1.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.listView1.HideSelection = false;
            this.listView1.LargeImageList = this.LargeImages;
            this.listView1.Location = new System.Drawing.Point(0, 146);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(1469, 360);
            this.listView1.SmallImageList = this.SmallImages;
            this.listView1.TabIndex = 0;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // col_ID
            // 
            this.col_ID.Text = "ID";
            this.col_ID.Width = 84;
            // 
            // col_firstName
            // 
            this.col_firstName.Text = "First Name";
            this.col_firstName.Width = 159;
            // 
            // col_lastName
            // 
            this.col_lastName.Text = "Last Name";
            this.col_lastName.Width = 207;
            // 
            // col_dateOfBirth
            // 
            this.col_dateOfBirth.Text = "Date of birth";
            this.col_dateOfBirth.Width = 191;
            // 
            // col_phone
            // 
            this.col_phone.Text = "Phone";
            this.col_phone.Width = 172;
            // 
            // col_email
            // 
            this.col_email.Text = "Email";
            this.col_email.Width = 284;
            // 
            // LargeImages
            // 
            this.LargeImages.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("LargeImages.ImageStream")));
            this.LargeImages.TransparentColor = System.Drawing.Color.Transparent;
            this.LargeImages.Images.SetKeyName(0, "user_female.png");
            this.LargeImages.Images.SetKeyName(1, "admin.png");
            // 
            // SmallImages
            // 
            this.SmallImages.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("SmallImages.ImageStream")));
            this.SmallImages.TransparentColor = System.Drawing.Color.Transparent;
            this.SmallImages.Images.SetKeyName(0, "user_female.png");
            this.SmallImages.Images.SetKeyName(1, "admin.png");
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "add.png");
            this.imageList1.Images.SetKeyName(1, "group.png");
            this.imageList1.Images.SetKeyName(2, "home.png");
            this.imageList1.Images.SetKeyName(3, "search_10421481.png");
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // TabControlForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1477, 541);
            this.Controls.Add(this.tabControl1);
            this.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.Name = "TabControlForm";
            this.Text = "TabControl Form";
            this.tabControl1.ResumeLayout(false);
            this.tab_home.ResumeLayout(false);
            this.tab_home.PerformLayout();
            this.tab_addStudent.ResumeLayout(false);
            this.tab_findStudent.ResumeLayout(false);
            this.tab_findStudent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_searchStudent)).EndInit();
            this.tab_students.ResumeLayout(false);
            this.tab_students.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tab_home;
        private System.Windows.Forms.TabPage tab_addStudent;
        private System.Windows.Forms.TabPage tab_findStudent;
        private System.Windows.Forms.TabPage tab_students;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_addStudent;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.ImageList LargeImages;
        private System.Windows.Forms.ImageList SmallImages;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader col_ID;
        private System.Windows.Forms.ColumnHeader col_firstName;
        private System.Windows.Forms.ColumnHeader col_lastName;
        private System.Windows.Forms.ColumnHeader col_dateOfBirth;
        private System.Windows.Forms.ColumnHeader col_phone;
        private System.Windows.Forms.ColumnHeader col_email;
        private System.Windows.Forms.Button btn_editStudentInfo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btn_deleteStudent;
        private System.Windows.Forms.ComboBox cb_viewMode;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.PictureBox pb_searchStudent;
        private System.Windows.Forms.MaskedTextBox mtxt_idInput;
    }
}