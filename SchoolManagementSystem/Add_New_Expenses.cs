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
    public partial class Add_New_Expenses : Form
    {
        Expenses_Details vmegrid;
        public Add_New_Expenses(Expenses_Details fg)
        {
            InitializeComponent();
            this.vmegrid = fg;
        }

        private void label6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            txtExpences.Text = "";
            txtType.Text = "";
            dateTimePicker1.Text = "";
            txtDescription.Text = "";
            txtAmount.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            vmegrid.dataGridView1.Rows.Add(txtType.Text,txtExpences.Text, dateTimePicker1.Text,txtDescription.Text, txtAmount.Text);

               if (string.IsNullOrWhiteSpace(txtType.Text ))
           
            {
                MessageBox.Show("Please fill in the required field!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        

    }
}
