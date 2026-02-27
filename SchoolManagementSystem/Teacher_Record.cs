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
     
    public partial class Teacher_Record : Form
    {
        Teacher_Registration vgrid;
        public Teacher_Record(Teacher_Registration fg)
        {
            InitializeComponent();
             this.vgrid = fg;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.CustomFormat = "dd/MM/yyy";
        }

        private void dateTimePicker1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Back)
            {
                dateTimePicker1.CustomFormat = "";
            }
        }

        private void Btn_Close_Click(object sender, EventArgs e)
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

        private void btnAdd_database_Click(object sender, EventArgs e)
        {
            vgrid.dataGridView1.Rows.Add(Staff_ID.Text, txt_Teacher_Name.Text, dateTimePicker1.Text, text_Gender.Text, txt_Phone.Text, txt_Email.Text, Teacher_Bank.Text, txtTeach_Bank_Branch.Text,
             txtTeacher_Account.Text, txtTeacher_Ssnit.Text,
            txtTeacher_Professional_Qualification.Text,
            txtTeach_Academic_Qualification.Text, txtTeacher_Status.Text, txtTeacher_Level.Text, txtTeacher_Function.Text, txtTeacher_Marital.Text,
            txtTeacher_Appointment.Text,txt_Teacher_Type.Text);

            if (string.IsNullOrWhiteSpace(Staff_ID.Text ))
           
            {
                MessageBox.Show("Please fill in the required field!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            
        }

        private void Btn_Add_Teacher_Click(object sender, EventArgs e)
        {



              String connectionString = "server=Localhost; Database=schoolmanagement; User ID=root;Password=;";

            //Replace with your connection string
            String query = "INSERT INTO teacherecord (StaffID,Name,BOD,Gender,contact,Address, " +
             "BOP,BBranch,AccountNumber,SSNIT,HPQ," +
            "HAQ,TeacherStatus," +
            "TeacherFunction,basiclevel,marital,BOA,TeacherType) " +
           " values(@EmployeeID,@Name,@DOB,@Gender,@contact,@Address" +
            "@BOP,@BBranch,@AccountNumber,@SSNIT,@HAQ,@TeacherStatus,@TeacherFunction" +
            "basiclevel,@marital,@DOA,@TeacherType)";
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        // Add parameters to the command
                        command.Parameters.AddWithValue("@StaffID", Staff_ID.Text);
                        command.Parameters.AddWithValue("@Name", txt_Teacher_Name.Text);
                        command.Parameters.AddWithValue("@DOB", dateTimePicker1.Text);
                        command.Parameters.AddWithValue("@Gender",text_Gender.Text);
                        command.Parameters.AddWithValue("@contact", txt_Phone.Text);
                        command.Parameters.AddWithValue("@Address", txt_Email.Text);
                        command.Parameters.AddWithValue("@BOP", Teacher_Bank.Text);
                        command.Parameters.AddWithValue("@BBranch", txtTeach_Bank_Branch.Text);
                        command.Parameters.AddWithValue("@AccountNumber", txtTeacher_Account.Text);
                        command.Parameters.AddWithValue("@SSNIT", txtTeacher_Ssnit.Text);
                        command.Parameters.AddWithValue("@HPQ", txtTeacher_Professional_Qualification.Text);
                  
                        command.Parameters.AddWithValue("@HAQ", txtTeach_Academic_Qualification.Text);
                        command.Parameters.AddWithValue("@TeacherStatus", txtTeacher_Status.Text);
                        command.Parameters.AddWithValue("@TeacherFunction", txtTeacher_Function.Text);
                        command.Parameters.AddWithValue("@basiclevel", txtTeacher_Level.Text);
                        command.Parameters.AddWithValue("@marital", txtTeacher_Marital.Text);
                        command.Parameters.AddWithValue("@DOA", txtTeacher_Appointment.Text);
                        command.Parameters.AddWithValue("@TeacherType", txt_Teacher_Type.Text);
                        
                        

                    }

                    MessageBox.Show("Data saved successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
           
        }

        }
    
            
            
        
    }

