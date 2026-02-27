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
    public partial class Update_Student_Login : Form
    {
        Student_Registration fgrid;
        int indexRow;
        public Update_Student_Login(Student_Registration fg)
        {
            InitializeComponent();
            this.fgrid = fg;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Btn_Update_Student_Click(object sender, EventArgs e)
        {
          
            

            DataGridViewRow newDataRow = fgrid.dataGridView1.Rows[indexRow];
            newDataRow.Cells[0].Value = txt_ID.Text;
            newDataRow.Cells[1].Value = txt_Student_Name.Text;
            newDataRow.Cells[2].Value = dateTimePicker1.Text;
            newDataRow.Cells[3].Value = txt_Gender.Text;
            newDataRow.Cells[4].Value = txt_Email.Text;
            newDataRow.Cells[5].Value = txt_Phone.Text;
            newDataRow.Cells[6].Value = txt_Father_Phone.Text;
            newDataRow.Cells[7].Value =  txt_Section.Text;
            newDataRow.Cells[8].Value = txt_Father_Name.Text;
            newDataRow.Cells[9].Value = txtFather_Occupation.Text;
            newDataRow.Cells[10].Value = txtFather_Email.Text;
            newDataRow.Cells[11].Value = txt_Mother_Name.Text;
            newDataRow.Cells[12].Value = txtMother_Occupation.Text;
            newDataRow.Cells[12].Value = txtMother_Email.Text;
            newDataRow.Cells[12].Value = txtMother_Contact.Text;
            newDataRow.Cells[12].Value = txt_Guardian_Name.Text;
            newDataRow.Cells[12].Value = txtGuardian_Contact.Text;
            newDataRow.Cells[12].Value = txtGuardian_Email.Text;
             
        }


        private void Btn_Clear_Click(object sender, EventArgs e)
        {
            txt_ID.Text = "";
            txt_Student_Name.Text = "";
            dateTimePicker1.Text = "";
            txt_Gender.Text = "";
            txt_Email.Text = "";
            txt_Phone.Text = "";
            txt_Father_Phone.Text = "";
            txt_Section.Text = "";
            txt_Father_Name.Text = "";
            txtFather_Occupation.Text = "";
            txtFather_Email.Text = "";
            txt_Mother_Name.Text = "";
            txtMother_Occupation.Text = "";
            txtMother_Email.Text = "";
            txtMother_Contact.Text = "";
            txt_Guardian_Name.Text = "";
            txtGuardian_Contact.Text = "";
            txtGuardian_Email.Text = "";
        }
    }
}
