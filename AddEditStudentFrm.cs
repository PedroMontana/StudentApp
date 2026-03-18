using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using static StudentApp.clsStudent;

namespace StudentApp
{
    internal partial class AddEditStudentForm : Form
    {
        private enum enMode{Add, Edit}
        private enMode _mode;

        private clsStudent _student;
        private Image _malePic, _femalePic;

        public AddEditStudentForm(clsStudent student, bool isNew = true)
        {
            InitializeComponent();
            _student = student;
            _malePic = Properties.Resources.admin;
            _femalePic = Properties.Resources.admin_female;
            _mode = isNew ? enMode.Add: enMode.Edit;
        }
        private void LoadStudentData()
        {
            txt_firstName.Text = _student.FirstName;
            txt_lastName.Text = _student.LastName;
            dtp_dateOfBirth.Value = _student.DateOfBirth;
            mtxt_phone.Text = _student.Phone;
            txt_email.Text = _student.Email;

            rb_male.Checked = _student.Gender == enGender.Male;
            rb_female.Checked = _student.Gender == enGender.Female;
        }
        private void AddEditStudentForm_Load(object sender, EventArgs e)
        {
            dtp_dateOfBirth.MinDate = DateTime.Today.AddYears(-30);
            dtp_dateOfBirth.MaxDate = DateTime.Today.AddYears(-18);

            if (_mode == enMode.Edit) // Update student
            {
                lbl_title.Text = "Update Student ID: " + _student.ID;
                LoadStudentData();
            }
            else //  add new student
            {
                dtp_dateOfBirth.Value = dtp_dateOfBirth.MaxDate;   
                dtp_dateOfBirth.Checked = false;
            }
        }
        private void btn_cancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
        private void UpdateStudentFromForm()
        {
            _student.FirstName = txt_firstName.Text.Trim();
            _student.LastName = txt_lastName.Text.Trim();
            _student.DateOfBirth = dtp_dateOfBirth.Value;
            _student.Phone = mtxt_phone.Text.Trim();
            _student.Email = txt_email.Text.Trim();
            _student.Gender = rb_male.Checked ? enGender.Male : enGender.Female;
        }
        private void btn_save_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren()) return;
            UpdateStudentFromForm();
            errorProvider1.Clear();
            DialogResult = DialogResult.OK;
            string action = _mode == enMode.Add ? "added" : "updated";

            MessageBox.Show(
                $"Student {action} successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )
        }
        private void rb_male_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_male.Checked)
                pb_studentPicture.Image = _malePic;
        }

        private void rb_female_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_female.Checked)
                pb_studentPicture.Image = _femalePic;
        }
        /////////// Inputs Validations ///////////
        private void txt_firstName_Validating(object sender, CancelEventArgs e)
        {
            if (!ValidationHelper.IsValidName(txt_firstName.Text))
            {
                errorProvider1.SetError(txt_firstName, "Enter a valid First Name (letters only).");
                e.Cancel = true;
            }
            else
                errorProvider1.SetError(txt_firstName, "");
        }
        private void txt_lastName_Validating(object sender, CancelEventArgs e)
        {
            if (!ValidationHelper.IsValidName(txt_lastName.Text))
            {
                errorProvider1.SetError(txt_lastName, "Enter a valid Last Name (letters only).");
                e.Cancel = true;
            }
            else
                errorProvider1.SetError(txt_lastName, "");
        }
        private void txt_email_Validating(object sender, CancelEventArgs e)
        {
            // if textBox has some text but Not valid email format => this allow optional email
            if (!string.IsNullOrWhiteSpace(txt_email.Text) && !ValidationHelper.IsValidEmail(txt_email.Text))
            {
                errorProvider1.SetError(txt_email, "Enter an email as 'user@domain.com' ");
                e.Cancel = true; // Prevent leaving textbox
            }
            else
            {
                errorProvider1.SetError(txt_email, "");
            }
        }
        private void mtxt_phone_Validating(object sender, CancelEventArgs e)
        {
            if (!mtxt_phone.MaskFull || !ValidationHelper.IsValidPhone(mtxt_phone.Text))
            {
                errorProvider1.SetError(mtxt_phone, "Phone number must be valid (format: 000-0000).");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(mtxt_phone, "");
            }
        }
        private void dtp_dateOfBirth_Validating(object sender, CancelEventArgs e)
        {
            //if (!ValidationHelper.IsValidBirthDate(dtp_dateOfBirth.Value))
            if (!dtp_dateOfBirth.Checked)
                {
                errorProvider1.SetError(dtp_dateOfBirth, "Select birth date.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(dtp_dateOfBirth, "");
            }
        }
    }
}


// Leap year if:
//  divisible by 4 but not by 100 or it is divisible by 400
//bool IsLeapYear(int year)
//{
//    return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
//}


/*
      this function Subtract X years from a given date
      in most of cases only the year will be changed:

      ie:  03/15/2026 - 18(years) = 03/15/2008   only year changed

           02/28/2018 - 18(years) = 02/28/2000   only year changed        


      special case:  02/29/2020   
      2020 is Leap year so Feb has 29 days 
      so:  02/29/2020 - 18(years) =  02/28/2002  
      2002 Not Leap  => Feb has 28 days 

   */

//private DateTime SubtractYears(DateTime date, int numOfYearsToSubtract)
//{
//    int year = date.Year - numOfYearsToSubtract;
//    int day = Math.Min(date.Day, DateTime.DaysInMonth(year, date.Month));
//    return new DateTime(year, date.Month, day);
//}

