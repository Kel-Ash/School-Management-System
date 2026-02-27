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
     
    public partial class FacultyDetails : Form
    {
      
        public FacultyDetails()
        {
            InitializeComponent();
             
        }

        private void btnClear_Class_Click(object sender, EventArgs e)
        {
            Faculty_Name.Text = "";
            Faculty_Dean.Text = "";
            Faculty_ID.Text = "";
            Faculty_Info.Text = "";
            Faculty_Department.Text = "";
            Faculty_Description.Text = "";

        }

        private void btnUpdateFaculty_Click(object sender, EventArgs e)
        {
            Update_Faculty dec = new Update_Faculty();
            dec.Show();
        }

        private void btnSave_Class_Click(object sender, EventArgs e)
        {
            String connectionString = "server=Localhost; Database=schoolmanagement; User ID=root;Password=;";

            //Replace with your connection string
            String query = "INSERT INTO facultyrecords (FacultyName,FacultyDean,FacultyID,Contact," +
             "NumDepartment,FacultyDescription )" +
             "values(@FacultyName,@FacultyDean,@Faculty_ID,@Faculty_Info,@Faculty_Department,@Faculty_Description)";
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        // Add parameters to the command
                        command.Parameters.AddWithValue("@FacultyName", Faculty_Name.Text);
                        command.Parameters.AddWithValue("@FacultyDean", Faculty_Dean.Text);
                        command.Parameters.AddWithValue("@FacultyID", Faculty_ID.Text);
                        command.Parameters.AddWithValue("@Contact", Faculty_Info.Text);
                        command.Parameters.AddWithValue("@NumDepartment", Faculty_Department.Text);
                        command.Parameters.AddWithValue("@FacultyDescription", Faculty_Description.Text);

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

      

      
       
       
      
        
      
        

      

     

     
       
    }
}
