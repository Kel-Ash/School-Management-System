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
    public partial class DepartmentDetails : Form
    {
       
        public DepartmentDetails()
        {
            InitializeComponent();
            
        }

        private void DepartmentDetails_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Class_Click(object sender, EventArgs e)
        {
            Department_Name.Text = "";
            Department_Dean.Text = "";
            Department_ID.Text = "";
            Department_Carr.Text = "";
            Department_Tech.Text = "";
        }

        private void btnAddClass_Click(object sender, EventArgs e)
        {
            Update_Department dec = new Update_Department();
            dec.Show();
        }

    }
}
