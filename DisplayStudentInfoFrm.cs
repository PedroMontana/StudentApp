using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentApp
{
    internal partial class DisplayStudentInfoForm : Form
    {
        clsStudent _student;
        Image _malePic, _femalePic;

        public DisplayStudentInfoForm(clsStudent student)
        {
            InitializeComponent();
            _student = student;
            _malePic = ResizeImage(Image.FromFile(@"C:\Users\kebab\Downloads\admin.png"), 118, 121);
            _femalePic = ResizeImage(Image.FromFile(@"C:\Users\kebab\Downloads\admin_female.png"), 118, 121);
        }

        private void DisplayStudentInfoFrm_Load(object sender, EventArgs e)
        {
            if (_student.Gender == clsStudent.enGender.Male)
                pb_studentPicture.Image = _malePic;
            else
                pb_studentPicture.Image = _femalePic;

            lbl_id.Text = _student.ID.ToString();
            lbl_firstName.Text = _student.FirstName;
            lbl_lastName.Text = _student.LastName;
            lbl_dateOfBirth.Text = _student.DateOfBirth.ToString("MM/dd/yyyy");
            lbl_phone.Text = _student.Phone;
            lbl_email.Text = _student.Email;
            lbl_gender.Text = _student.GenderText;
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public Image ResizeImage(Image img, int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.DrawImage(img, 0, 0, width, height);
            }

            return bmp;
        }
    }
}
