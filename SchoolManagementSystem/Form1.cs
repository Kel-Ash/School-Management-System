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
using System.Data;



namespace SchoolManagementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        String connectionString = "datasource=127.0.0.1;port=3306;username=root; password=;database=schoolmanagement;";

        public void login()
        {
            String query = "SELECT * FROM school_db WHERE username='" + txtUsername.Text + "' AND password ='" + txtPassword.Text + "'";

            //prepare to connect
            MySqlConnection databaseConnection = new MySqlConnection(connectionString);
            MySqlCommand commandDatabase = new MySqlCommand(query, databaseConnection);
            commandDatabase.CommandTimeout = 60;
            MySqlDataReader reader;

            try
            {
                databaseConnection.Open();
                reader = commandDatabase.ExecuteReader();

                if (reader.HasRows)
                {
                    //while (reader.Read())
                    //  {
                    // MessageBox.Show("Login to Mainpage");
                    DashBoard mn = new DashBoard();
                    mn.Show();
                    this.Hide();
                    // }
                }

                else
                {
                    MessageBox.Show("Invalid username or password");
                }

                databaseConnection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

      

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {

                txtPassword.UseSystemPasswordChar = true;
            }
                 
        }

        private void LogIn_Button_Click(object sender, EventArgs e)
        {
            login();
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please fill in the required field to Login!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }

           
        }

       

        private void button2_Click(object sender, EventArgs e)
        {
            RegistrationForm reg = new RegistrationForm();
            reg.Show();
            this.Hide();

        }

        private void label5_Click(object sender, EventArgs e)
        {
            Second_Code sc = new Second_Code();
                this.Hide();
              sc.Show();
        }

       


       

     


       
      

       


       

        
    }
}
