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

   
    public partial class Update_Class : Form
    {
         Class_Details feegrids;
         int indexRow;
        
        public Update_Class(Class_Details fig)
        {
            InitializeComponent();
             this.feegrids = fig;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void txtClear_Class_Click(object sender, EventArgs e)
        {
            txtclassName.Text = "";
            txtclassNumber.Text = "";
            txtclassChair.Text = "";
            txtclassTable.Text = "";
            txtroomNumber.Text = "";
            txtclassStream.Text = "";
        }

        private void txtClass_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClass_Save_Click(object sender, EventArgs e)
        {
            DataGridViewRow newDataRow = feegrids.dataGridView1.Rows[indexRow];
            newDataRow.Cells[0].Value = txtclassName.Text;
            newDataRow.Cells[1].Value = txtclassNumber.Text;
            newDataRow.Cells[2].Value = txtclassChair.Text;
            newDataRow.Cells[3].Value = txtclassTable.Text;
            newDataRow.Cells[4].Value = txtroomNumber.Text;
            newDataRow.Cells[5].Value = txtclassStream.Text;
            
        }

        private void SearchData_Click(object sender, EventArgs e)
        {
            
        }

       
        

       
        
    }
}
