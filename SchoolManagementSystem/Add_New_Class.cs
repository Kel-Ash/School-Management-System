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
    public partial class Add_New_Class : Form
    {
        Class_Details feegrid;
        public Add_New_Class(Class_Details fggg)
        {
            InitializeComponent();
            this.feegrid = fggg;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Class_Click(object sender, EventArgs e)
        {
            Class_Name.Text = "";
            Number_Student.Text = "";
            Number_Chair.Text = "";
            Number_Table.Text = "";
            Number_Room.Text = "";
            Number_Stream.Text = "";
        }

        private void btnClose_Class_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddClass_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Class_Name.Text))
            {
                MessageBox.Show("Please fill in the required field!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }


            feegrid.dataGridView1.Rows.Add(Class_Name.Text, Number_Student.Text, Number_Chair.Text, Number_Table.Text, Number_Room.Text, Number_Stream.Text);
        }

        private void btnSave_Class_Click(object sender, EventArgs e)
        {
            String connectionString = "server=Localhost; Database=schoolmanagement; User ID=root;Password=;";

            //Replace with your connection string
            String query = "INSERT INTO classrecord (Name,No_Of_Students,No_Of_Chairs," +
             "No_Of_Tables,Room_Number,Stream) " +
           " values(@Name,@No_Of_Students,@No_Of_Chairs,@No_Of_Tables" +
            "@No_Of_Tables,@Room_Number,@Stream)";
            
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        // Add parameters to the command
                        command.Parameters.AddWithValue("@Name", Class_Name.Text);
                        command.Parameters.AddWithValue("@No_Of_Students", Number_Student.Text);
                        command.Parameters.AddWithValue("@No_Of_Chairs", Number_Chair.Text);
                        command.Parameters.AddWithValue("@No_Of_Tables", Number_Table.Text);
                        command.Parameters.AddWithValue("@Room_Number", Number_Room.Text);
                        command.Parameters.AddWithValue("@Stream", Number_Stream.Text);
                        command.ExecuteNonQuery();
                      //  connection.Close();
                       

                        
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
