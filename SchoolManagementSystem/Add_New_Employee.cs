using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data.SqlClient;

namespace SchoolManagementSystem
{
    public partial class Add_New_Employee : Form
    {
        Employee_Detailed_Form fegrid;
        public Add_New_Employee(Employee_Detailed_Form fgg)
        {
            InitializeComponent();
            this.fegrid = fgg;
        }

      

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_database_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EMP_ID.Text))
            {
                MessageBox.Show("Please fill in the required field!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }


            fegrid.dataGridView1.Rows.Add(EMP_ID.Text, txt_Employee_Name.Text, dateTimePicker1.Text,
                txt_Gender_Employee.Text, txt_Phone_Employee.Text, txt_Email_Employee.Text, Employee_Bank.Text,
                txtEmployee_Bank_Branch, txtEmployee_Account.Text, txtEmployee_Ssnit.Text, txtEmployee_Professional_Qualification.Text,
                txtEmployee_Academic_Qualification.Text, txtEmployee_Status.Text, txtEmployee_Level.Text,
                txtEmployee_Function.Text, txtEmployee_Marital.Text, txtEmployee_Appointment.Text, txtGhana_Card.Text);

        }

        private void Btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Btn_Clear_Click(object sender, EventArgs e)
        {
            EMP_ID.Text ="";
            txt_Employee_Name.Text = ""; 
            dateTimePicker1.Text = "";
            txt_Gender_Employee.Text = ""; 
            txt_Email_Employee.Text = ""; 
            txt_Phone_Employee.Text =""; 
             txtEmployee_Ssnit.Text = "";
            txtEmployee_Account.Text =""; 
            txtEmployee_Professional_Qualification.Text ="";
           
            txtEmployee_Academic_Qualification.Text ="";
             txtEmployee_Status.Text = "";
            txtEmployee_Level.Text ="";
            txtEmployee_Function.Text = "";
            txtEmployee_Marital.Text ="";
            txtEmployee_Appointment.Text ="";
            txtGhana_Card.Text ="";
            Employee_Bank.Text = "";

        }

        private void Btn_Add_Teacher_Click(object sender, EventArgs e)
        {

            String connectionString = "server=Localhost; Database=schoolmanagement; User ID=root;Password=;";

            //Replace with your connection string
            String query = "INSERT INTO employeerecord (EmployeeID,Name,BOD,Gender,contact,Address, " +
             "BOP,BBranch,AccountNumber,SSNIT,HPQ," +
            "MEQ,HAQ,WPS," +
            "Rank,marital,BOA,GhanaCard) " +
           " values(@EmployeeID,@Name,@DOB,@Gender,@contact,@Address" +
            "@BOP,@BBranch,@AccountNumber,@SSNIT,@HPQ,@MEQ,@Rank" +
            "HAQ,@WPS,@marital,@BOA,@GhanaCard)";
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        // Add parameters to the command
                        command.Parameters.AddWithValue("@EmplyeeID", EMP_ID.Text);
                        command.Parameters.AddWithValue("@Name", txt_Employee_Name.Text);
                        command.Parameters.AddWithValue("@DOB", dateTimePicker1.Text);
                        command.Parameters.AddWithValue("@Gender", txt_Gender_Employee.Text);
                        command.Parameters.AddWithValue("@contact", txt_Phone_Employee.Text);
                        command.Parameters.AddWithValue("@Address", txt_Email_Employee.Text);
                        command.Parameters.AddWithValue("@BOP", Employee_Bank.Text);
                        command.Parameters.AddWithValue("@BBranch", txtEmployee_Bank_Branch.Text);
                        command.Parameters.AddWithValue("@AccountNumber", txtEmployee_Account.Text);
                        command.Parameters.AddWithValue("@SSNIT", txtEmployee_Ssnit.Text);
                        command.Parameters.AddWithValue("@HPQ", txtEmployee_Professional_Qualification.Text);
                        command.Parameters.AddWithValue("@MEQ", txtEmployee_Status);
                        command.Parameters.AddWithValue("@Rank", txtEmployee_Academic_Qualification.Text);
                        command.Parameters.AddWithValue("@HAQ", txtEmployee_Level.Text);
                        command.Parameters.AddWithValue("@WPS", txtEmployee_Function.Text);
                        command.Parameters.AddWithValue("@marital", txtEmployee_Marital.Text);
                        command.Parameters.AddWithValue("@BOA", txtEmployee_Appointment.Text);
                        command.Parameters.AddWithValue("@GhanaCard", txtGhana_Card.Text);
                      
                        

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
