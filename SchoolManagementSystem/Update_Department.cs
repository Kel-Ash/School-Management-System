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
    public partial class Update_Department : Form
    {
        public Update_Department()
        {
            InitializeComponent();
        }

        private void btn_clear_Faculty_Click(object sender, EventArgs e)
        {
            Department_Name.Text = "";
            Department_Dean.Text = "";
            Department_ID.Text = "";
            Department_Carr.Text = "";
            Department_Tech.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnFaculty_Update_Click(object sender, EventArgs e)
        {
            String connectionString = "server=Localhost; Database=schoolmanagement; User ID=root;Password=;";

            //Replace with your connection string
            String query = "UPDATE facultyrecords  SET(DepartmentName,DepHead,Facilities,Curriculum," +
             "Technologies )" +
             "values(@DepartmentName,@DepHead,@Facilities,@Curriculum,@Technology)";
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        // Add parameters to the command
                        command.Parameters.AddWithValue("@DepartmentName", Department_Name.Text);
                        command.Parameters.AddWithValue("@DepHead", Department_Dean.Text);
                        command.Parameters.AddWithValue("@Facilities", Department_ID.Text);
                        command.Parameters.AddWithValue("@Curriculum", Department_Carr.Text);
                        command.Parameters.AddWithValue("@Technologies", Department_Tech.Text);
                 

                         //command.ExecuteNonQuery();
                        connection.Close();

                    }

                    MessageBox.Show("Data Updated successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
        }

       
    }
}
