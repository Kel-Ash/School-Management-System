using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SchoolManagementSystem
{
    public partial class Teacher_Registration : Form
    {
        
        public Teacher_Registration()
        {
            InitializeComponent();
        }
        DataTable dt = new DataTable();

        private void Btn_Add_Teacher_Click(object sender, EventArgs e)
        {
            Teacher_Record js = new Teacher_Record(this);
            js.ShowDialog();
        }

        private void btn_Delete_Teacher_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do You Want to Remove This Row", "Remove Row", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
            }
            else
            {
                MessageBox.Show("Row Not Removed", "Remove Row", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
           
            string searchText = searchtxt.Text;
            if (!String.IsNullOrEmpty(searchText))
            {
                SearchInDataGrid(searchText);
            }
        }

        private void SearchInDataGrid(String searchText)
        {
            dataGridView1.ClearSelection();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value.ToString().Contains(searchText))
                    {
                        row.Selected = true;
                            
                    }
                }

            }
        }


        private void Btn_Update_Teacher_Click(object sender, EventArgs e)
        {
            Update_Teacher_Login log = new Update_Teacher_Login(this);
            log.Show();
            
        }

       

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Update_Teacher_Login myform = new Update_Teacher_Login(this);

            myform.Staff_ID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            myform.txt_Teacher_Name.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            myform.dateTimePicker1.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            myform.text_Gender.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            myform.txt_Email.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            myform.txt_Phone.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            myform.Teacher_Bank.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            myform.txtTeach_Bank_Branch.Text = dataGridView1.CurrentRow.Cells[7].Value.ToString();
            myform.txtTeacher_Account.Text = dataGridView1.CurrentRow.Cells[8].Value.ToString();
            myform.txtTeacher_Professional_Qualification.Text = dataGridView1.CurrentRow.Cells[9].Value.ToString();
            myform.txtTeacher_Ssnit.Text = dataGridView1.CurrentRow.Cells[10].Value.ToString();
            myform.txtTeach_Academic_Qualification.Text = dataGridView1.CurrentRow.Cells[11].Value.ToString();
            myform.txtTeacher_Status.Text = dataGridView1.CurrentRow.Cells[12].Value.ToString();
            myform.txtTeacher_Level.Text = dataGridView1.CurrentRow.Cells[13].Value.ToString();
            myform.txtTeacher_Function.Text = dataGridView1.CurrentRow.Cells[14].Value.ToString();
            myform.txtTeacher_Marital.Text = dataGridView1.CurrentRow.Cells[15].Value.ToString();
            myform.txtTeacher_Appointment.Text = dataGridView1.CurrentRow.Cells[16].Value.ToString();
            myform.txt_Teacher_Type.Text = dataGridView1.CurrentRow.Cells[17].Value.ToString();

            myform.ShowDialog();
        }
        Bitmap bitmap;
        private void Btn_Print_Click(object sender, EventArgs e)
        {
            int height = dataGridView1.Height;
            dataGridView1.Height = dataGridView1.RowCount * dataGridView1.RowTemplate.Height * 2;
            bitmap = new Bitmap(dataGridView1.Width, dataGridView1.Height);
            dataGridView1.DrawToBitmap(bitmap, new Rectangle(0, 0, dataGridView1.Width, dataGridView1.Height));
            printPreviewDialog1.PrintPreviewControl.Zoom = 1;
            printPreviewDialog1.ShowDialog();
            dataGridView1.Height = height;
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawImage(bitmap, 0, 0);
        }

       

       
    }
}
