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
    public partial class DashBoard : Form
    {
        public DashBoard()
        {
            InitializeComponent();
        }

        private void DashBoard_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void btnStudent_Click_1(object sender, EventArgs e)
        {
            Student_Registration js = new Student_Registration();
            js.ShowDialog();

        }

        private void btnTeachers_Click_1(object sender, EventArgs e)
        {
            new Teacher_Registration().ShowDialog();
        }

       

        private void btnStaff_Click(object sender, EventArgs e)
        {
           Employee_Detailed_Form ane = new Employee_Detailed_Form();
            ane.Show();
        }

        private void btnExpenses_Click(object sender, EventArgs e)
        {
            Expenses_Details detal = new Expenses_Details();
            detal.Show();
        }

        private void ClassBtn_Click(object sender, EventArgs e)
        {
            Class_Details newp = new Class_Details();
            newp.Show();
        }

        private void btnclass_Click(object sender, EventArgs e)
        {
            Faculty_and_Department fac = new Faculty_and_Department();
            fac.Show();
        }

       

       

       


       


        
    }
}
