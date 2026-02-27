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
    public partial class Faculty_and_Department : Form
    {

     //  FacultyGridView fgrid;
        DepartmentDetails department;
        FacultyDetails faculty;
        FacultyGridView viewfaculty;
        DepartmentGridView viewDepartment;
        public Faculty_and_Department()
        {
            InitializeComponent();
         //   this.fgrid = fg;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       

        private void Btn_Faculty_Click(object sender, EventArgs e)
        {
            
            
            if (faculty == null)
            {
                faculty = new FacultyDetails();
                faculty.FormClosed += Faculty_FormClosed;
                faculty.MdiParent =this ;
                faculty.Show();

            }
            else
            {
                faculty.Activate();

            }

        }

        private void Faculty_FormClosed(Object sender, FormClosedEventArgs e)
        {
            faculty = null;
        }



        private void Btn_Department_Click(object sender, EventArgs e)
        {

            if (department == null)
            {
               department = new DepartmentDetails();
                department.FormClosed += Department_FormClosed;
                department.MdiParent = this;
                department.Show();

            }
            else
            {
                department.Activate();

            }
        }

        private void Department_FormClosed(Object sender, FormClosedEventArgs e)
        {
            department = null;
        }

        private void View_Faculty_Click(object sender, EventArgs e)
        {
            if (viewfaculty == null)
            {
              viewfaculty = new FacultyGridView();
              viewfaculty.FormClosed +=ViewFaculty_FormClosed;
              viewfaculty.MdiParent = this;
              viewfaculty.Show();

            }
            else
            {
                viewfaculty.Activate();

            }
        }

        private void ViewFaculty_FormClosed(Object sender, FormClosedEventArgs e)
        {
           viewfaculty = null;
        }

        private void ViewDepartment_Click(object sender, EventArgs e)
        {
            if (viewDepartment == null)
            {
                viewDepartment = new DepartmentGridView();
                viewDepartment.FormClosed += ViewDepartment_FormClosed;
                viewDepartment.MdiParent = this;
                viewDepartment.Show();

            }
            else
            {
                viewDepartment.Activate();

            }
        }
        private void ViewDepartment_FormClosed(Object sender, FormClosedEventArgs e)
        {
            viewfaculty = null;
        }

       
       

        
            


      
       
       

       

       
    }
}
