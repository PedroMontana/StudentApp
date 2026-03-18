using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace StudentApp
{
    internal partial class TabControlForm : Form
    {
        private List<clsStudent> _students;
        public TabControlForm()
        {
            InitializeComponent();
            _students = new List<clsStudent>();
        }

        ////________________________ Add Student Tab ________________________//

        private void btn_addStudent_Click(object sender, EventArgs e)
        {
            clsStudent NewStudent = new clsStudent(_students.Count + 1);
            using (Form frm = new AddEditStudentForm(NewStudent)) 
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    _students.Add(NewStudent);
                    NewStudent.Print();
                }
            }
        }


        //________________________ Students Tab ________________________//

        private void tab_students_Enter(object sender, EventArgs e)
        {
            cb_viewMode.SelectedIndex = 0; // set View = Details as default
            _FillListViewWithStudents();
        }

        private void _FillListViewWithStudents()
        {
                listView1.Items.Clear();
                foreach (clsStudent st in _students)
                {
                    ListViewItem item = new ListViewItem(st.ID.ToString());
                    item.SubItems.Add(st.FirstName);
                    item.SubItems.Add(st.LastName);
                    item.SubItems.Add(st.DateOfBirth.ToString("MM/dd/yyyy"));
                    item.SubItems.Add(st.Phone);
                    item.SubItems.Add(st.Email);
                    item.ImageIndex = st.Gender == clsStudent.enGender.Male ? 1 : 0;
                    listView1.Items.Add(item);
                }
        }

        private void cb_viewMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cb_viewMode.SelectedItem.ToString())
            {
                case "Details":
                    listView1.View = View.Details;
                    break;
                case "LargeIcon":
                    listView1.View = View.LargeIcon;
                    break;
                case "SmallIcon":
                    listView1.View = View.SmallIcon;
                    break;
                case "Tile":
                    listView1.View = View.Tile;
                    break;
                case "List":
                    listView1.View = View.List;
                    break;
                default:
                    listView1.View = View.Details;
                    break;
            }
        }
        private void btn_deleteStudent_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                if (MessageBox.Show("Are you sure you want delete this Item ?", "Warning",
                   MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.OK)
                {
                    int id = Convert.ToInt32(listView1.SelectedItems[0].Text);
                    clsStudent st = _FindStudentById(id);
                    if (st == null)
                    {
                        MessageBox.Show("No Student exists with this ID !!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _students.Remove(st);
                    listView1.Items.RemoveAt(listView1.SelectedIndices[0]);
                    //listView1.Items.Remove(listView1.SelectedItems[0]);
                    //listView1.SelectedItems[0].Remove();
                }
            }
            else MessageBox.Show("Nothing is selected to delete!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btn_editStudentInfo_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                int id = Convert.ToInt32(listView1.SelectedItems[0].Text);
                clsStudent st = _FindStudentById(id);

                if (st == null)
                {
                    MessageBox.Show("No Student exists with this ID !!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                new AddEditStudentForm(st, false).ShowDialog();
                _FillListViewWithStudents();
            }
            else MessageBox.Show("Nothing is selected to Edit!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        
        //________________________ FindStudent Tab ________________________//

        private clsStudent _FindStudentById(int id)
        {
            foreach (clsStudent st in _students)
                if (st.ID == id)
                    return st;
            return null;
        }

        private void mtxt_idInput_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            MessageBox.Show("Invalid ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            mtxt_idInput.Clear();
            mtxt_idInput.Focus();
        }
        
        private void _FindStudent()
        {
            int id;
            if(int.TryParse(mtxt_idInput.Text, out id))
            {
                clsStudent st = _FindStudentById(id);
                if (st != null)
                    new DisplayStudentInfoForm(st).ShowDialog();
                else MessageBox.Show("ID Not found!. Try again", "Ivalid ID", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else MessageBox.Show("Invalid ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            
            mtxt_idInput.Clear();
            mtxt_idInput.Focus();
        }
        private void pb_searchStudent_Click(object sender, EventArgs e)
        {
            _FindStudent();
        }

        private void mtxt_idInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Console.WriteLine($"e.KeyChar {Convert.ToInt16(e.KeyChar)}");
            if(Convert.ToInt16(e.KeyChar) == 13) // Enter Key pressed
                _FindStudent();
        }
    }
}
