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
    public partial class FacultyGridView : Form
    {
        public FacultyGridView()
        {
            InitializeComponent();
        }

        Bitmap bitmap;
        private void btnPrint_Click(object sender, EventArgs e)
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


        private void btn_Delete_Faculty_Click(object sender, EventArgs e)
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

        private void btnSearchEmployee_Click(object sender, EventArgs e)
        {
            string searchText = Facultysearchtxt.Text;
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

        private void Btn_Update_Faculty_Click(object sender, EventArgs e)
        {
            Update_Faculty dec = new Update_Faculty();
            dec.Show();
        }

        private void FacultyGridView_Load(object sender, EventArgs e)
        {

        }

       
    }
}
