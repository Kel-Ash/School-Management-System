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
    public partial class Student_Registration : Form
    {

        
      //  String connectionString = "datasource=127.0.0.1;port=3306;username=root; password=;database=schoolmanagement;";
        public Student_Registration()
        {
            InitializeComponent();
       
        }

        private void Btn_Add_Student_Click(object sender, EventArgs e)
        {
            new Student_Record(this).ShowDialog();


        }

      

        private void btn_Delete_Student_Click(object sender, EventArgs e)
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
             
            string searchText = studentsearchtxt.Text;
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

      

        private void Btn_Update_Student_Click(object sender, EventArgs e)
        {
            Update_Student_Login update = new Update_Student_Login(this);
            update.ShowDialog();
        }

      

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Update_Student_Login myform = new Update_Student_Login(this);

            myform.txt_ID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            myform.txt_Student_Name.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            myform.dateTimePicker1.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            myform.txt_Gender.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            myform.txt_Email.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            myform.txt_Phone.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            myform.txt_Section.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            myform.txt_Father_Phone.Text = dataGridView1.CurrentRow.Cells[7].Value.ToString();
            myform.txt_Father_Name.Text = dataGridView1.CurrentRow.Cells[8].Value.ToString();
            myform.txtFather_Occupation.Text = dataGridView1.CurrentRow.Cells[9].Value.ToString();
            myform.txtFather_Email.Text = dataGridView1.CurrentRow.Cells[10].Value.ToString();
            myform.txt_Mother_Name.Text = dataGridView1.CurrentRow.Cells[11].Value.ToString();
            myform.txtMother_Occupation.Text = dataGridView1.CurrentRow.Cells[12].Value.ToString();
            myform.txtMother_Email.Text = dataGridView1.CurrentRow.Cells[13].Value.ToString();
            myform.txtMother_Contact.Text = dataGridView1.CurrentRow.Cells[14].Value.ToString();
            myform.txt_Guardian_Name.Text = dataGridView1.CurrentRow.Cells[15].Value.ToString();
            myform.txtGuardian_Contact.Text = dataGridView1.CurrentRow.Cells[16].Value.ToString();
            myform.txtGuardian_Email.Text = dataGridView1.CurrentRow.Cells[17].Value.ToString();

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

  

        private void printDocument1_PrintPage_1(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawImage(bitmap, 0, 0);
        }


       

       


                

        
        

       

       

       
    }
}
