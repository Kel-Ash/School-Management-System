using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SchoolManagementSystem
{
    public partial class Class_Details : Form
    {
        public Class_Details()
        {
            InitializeComponent();
        }

        private void Btn_Add_Student_Click(object sender, EventArgs e)
        {
            Add_New_Class add = new Add_New_Class(this);
            add.Show();
        }

        private void Btn_Update_Student_Click(object sender, EventArgs e)
        {
            Update_Class cals = new Update_Class(this);
            cals.Show();
        }


        private void btnSearchClass_Click(object sender, EventArgs e)
        {
            string searchText = classsearchtxt.Text;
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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Update_Class myform = new Update_Class(this);

            myform.txtclassName.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            myform.txtclassNumber.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            myform.txtclassChair.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            myform.txtclassTable.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            myform.txtroomNumber.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            myform.txtclassStream.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
  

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
