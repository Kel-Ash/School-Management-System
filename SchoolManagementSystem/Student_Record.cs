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
    public partial class Student_Record : Form
    {
        
        Student_Registration fgrid;
        public Student_Record( Student_Registration fg)
        {
            InitializeComponent();
            this.fgrid = fg;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.CustomFormat = "dd/MM/yyy";
        }

        private void dateTimePicker1_KeyPress(object sender, KeyPressEventArgs e)
        {
            dateTimePicker1.CustomFormat = "";
        }

        private void Btn_Save_Student_Click(object sender, EventArgs e)
        {
            String connectionString = "server=Localhost; Database=schoolmanagement; User ID=root;Password=;";

            //Replace with your connection string
            String query = "INSERT INTO student_logbase (StudentID,Student_Name,DOB,Gender,phone,Email," +
             "Grade,Father_Name,Father_Occupation,Father_Email,Father_Phone,Mother_Name," +
            "Mother_Occupation,Mother_Address,Mother_Number," +
            " Guardian,Guardian_Number,Guardain_Address) " +
           " values(@StudentID,@Student_Name,@DOB,@Gender,@phone,@Email" +
            "@Grade,@Father_Name,@Father_Occupaton,@Father_Email,@Father_Phone,@Mother_Name,@Mother_Occupation" +
            "Mother_Address,@Mother_Number,@Guardian,@Guardian_Number,@Guardian_Address)";
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        // Add parameters to the command
                        command.Parameters.AddWithValue("@StudentID", txt_ID.Text);
                        command.Parameters.AddWithValue("@Student_Name", txt_Student_Name.Text);
                        command.Parameters.AddWithValue("@DOB", dateTimePicker1.Text);
                        command.Parameters.AddWithValue("@Gender", txt_Gender.Text);
                        command.Parameters.AddWithValue("@phone", txt_Phone.Text);
                        command.Parameters.AddWithValue("@Email", txt_Email.Text);
                        command.Parameters.AddWithValue("@Grade", txt_Grade.Text);
                        command.Parameters.AddWithValue("@Father_Phone", txt_Father_Phone.Text);                       
                        command.Parameters.AddWithValue("@Father_Name", txt_Father_Name.Text);
                        command.Parameters.AddWithValue("@Father_Occupation", txtFather_Occupation.Text);
                        command.Parameters.AddWithValue("@Father_Email", txtFather_Email.Text);
                        command.Parameters.AddWithValue("@Mother_Name", txt_Mother_Name.Text);
                        command.Parameters.AddWithValue("@Mother_Occupation", txtMother_Occupation.Text);
                        command.Parameters.AddWithValue("@Mother_Address", txtMother_Email.Text);
                        command.Parameters.AddWithValue("@Mother_Number", txtMother_Contact.Text);
                        command.Parameters.AddWithValue("@Guardian", txt_Guardian_Name.Text);
                        command.Parameters.AddWithValue("@Guardian_Number", txtGuardian_Contact.Text);
                        command.Parameters.AddWithValue("@Guardian_Address", txtGuardian_Email.Text);

                      // command.ExecuteNonQuery();
                        connection.Close();

                        }

                    MessageBox.Show("Data saved successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
           
        }

        private void Btn_Clear_Click(object sender, EventArgs e)
        {
            txt_ID.Text = "";
            txt_Student_Name.Text = "";
            dateTimePicker1.Text = "";
            txt_Gender.Text = "";
            txt_Email.Text = "";
            txt_Phone.Text = "";
            txt_Grade.Text = "";
            txt_Father_Phone.Text = "";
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

        private void Btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_database_Click(object sender, EventArgs e)
        {
              if (string.IsNullOrWhiteSpace(txt_ID.Text))
            {
                MessageBox.Show("Please fill in the required field!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            fgrid.dataGridView1.Rows.Add(txt_ID.Text, txt_Student_Name.Text, dateTimePicker1.Text, txt_Gender.Text, txt_Phone.Text, txt_Email.Text, txt_Grade.Text, txt_Father_Name.Text, txtFather_Occupation.Text,
            txtFather_Email.Text, txt_Father_Phone.Text,txt_Mother_Name.Text,
            txtMother_Occupation.Text, txtMother_Email.Text, txtMother_Contact.Text, txt_Guardian_Name.Text, txtGuardian_Contact.Text, txtGuardian_Email.Text);

            
        }

     

        

       

        
    }
}
