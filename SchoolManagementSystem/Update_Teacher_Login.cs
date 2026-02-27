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
    public partial class Update_Teacher_Login : Form
    {
        Teacher_Registration fgrid;
        int indexRow;
        public Update_Teacher_Login(Teacher_Registration fg)
        {
            InitializeComponent();
            this.fgrid = fg;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Btn_Clear_Click(object sender, EventArgs e)
        {
            Staff_ID.Text = "";
            txt_Teacher_Name.Text = "";
            dateTimePicker1.Text = "";
            text_Gender.Text = "";
            txt_Email.Text = "";
            txt_Phone.Text = "";
            txt_Email.Text = "";
            Teacher_Bank.Text = "";
            txtTeach_Bank_Branch.Text = "";
            txtTeacher_Account.Text = "";
            txtTeacher_Professional_Qualification.Text = "";
            txtTeacher_Ssnit.Text = "";
            txtTeach_Academic_Qualification.Text = "";
            txtTeacher_Status.Text = "";
            txtTeacher_Level.Text = "";
            txtTeacher_Function.Text = "";
            txtTeacher_Marital.Text = "";
            txtTeacher_Appointment.Text = "";
            txt_Teacher_Type.Text = "";
        }

        private void Btn_Update_Student_Click(object sender, EventArgs e)
        {
            DataGridViewRow newDataRow = fgrid.dataGridView1.Rows[indexRow];
            newDataRow.Cells[0].Value = Staff_ID.Text;
            newDataRow.Cells[1].Value = txt_Teacher_Name.Text;
            newDataRow.Cells[2].Value = dateTimePicker1.Text;
            newDataRow.Cells[3].Value = text_Gender.Text;
            newDataRow.Cells[4].Value = txt_Email.Text;
            newDataRow.Cells[5].Value = txt_Phone.Text;
            newDataRow.Cells[6].Value = Teacher_Bank.Text;
            newDataRow.Cells[7].Value = txtTeach_Bank_Branch.Text;
            newDataRow.Cells[8].Value = txtTeacher_Account.Text;
            newDataRow.Cells[9].Value = txtTeacher_Professional_Qualification.Text;
            newDataRow.Cells[10].Value = txtTeacher_Ssnit.Text;
            newDataRow.Cells[11].Value = txtTeach_Academic_Qualification.Text;
            newDataRow.Cells[12].Value = txtTeacher_Status.Text;
            newDataRow.Cells[12].Value = txtTeacher_Level.Text;
            newDataRow.Cells[12].Value = txtTeacher_Function.Text;
            newDataRow.Cells[12].Value = txtTeacher_Marital.Text;
            newDataRow.Cells[12].Value = txtTeacher_Appointment.Text;
            newDataRow.Cells[12].Value = txt_Teacher_Type.Text;
        }
    }
}
