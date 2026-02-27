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
    public partial class RegistrationForm : Form
    {
      private  String connectionString = "datasource=127.0.0.1;port=3306;username=root; password=;database=schoolmanagement;";
        public RegistrationForm()
        {
            InitializeComponent();
        }

       

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (Register_Showpassword.Checked == true)
            {
                Register_Password.UseSystemPasswordChar = false;
                confirm_password.UseSystemPasswordChar = false;
            }
            else
            {

                Register_Password.UseSystemPasswordChar = true;
                confirm_password.UseSystemPasswordChar = true;
            }
        }

      

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
            

        }

        private void RegisterSign_btn_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Hide();
        }

        private void Register_btn_Click(object sender, EventArgs e)
        {
            if (Register_Username.Text == "" || Register_Password.Text == "" || confirm_password.Text == "")
            {
                MessageBox.Show("Please fill all blank fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
            {
                using (MySqlConnection connect = new MySqlConnection(connectionString))
                {
                    connect.Open();

                    string checkUsers = " select Username From school_db where Username = @usern";

                    using (MySqlCommand checkU = new MySqlCommand(checkUsers, connect))

                    {
                        checkU.Parameters.AddWithValue("@usern", Register_Username.Text.Trim());
                        MySqlDataAdapter adapter = new MySqlDataAdapter(checkU);
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        if(table.Rows.Count != 0)
                        {
                            string tempEmail = Register_Username.Text.Substring(0, 1).ToUpper() + Register_Username.Text.Substring(1);
                            MessageBox.Show(""+Register_Username.Text+" is exiting already", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else if(Register_Password.Text.Length < 8)
                        {
                            MessageBox.Show("Invalid password, Password is less Than Eight characters", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else if (Register_Password.Text != confirm_password.Text)
                        {
                         MessageBox.Show("Password does not Match", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                        string query = "Insert into school_db (Username ,Password, Role, status,date_register)"+ 
                           " values(@usern, @pass,@role,@status,@date_register)";

                            using(MySqlCommand cmd = new MySqlCommand(query, connect))
                            {
                                cmd.Parameters.AddWithValue("@usern",Register_Username.Text.Trim());
                                cmd.Parameters.AddWithValue("@pass",Register_Password.Text.Trim());
                                 cmd.Parameters.AddWithValue("@role","Staff"); 
                                 cmd.Parameters.AddWithValue("@status","Active");
                                
                                DateTime today =  DateTime.Today;
                                cmd.Parameters.AddWithValue("@date_register","today");

                                cmd.ExecuteNonQuery();

                                MessageBox.Show("Registered successfully", "Information Message",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                                Form1 login = new Form1();
                                this.Hide();
                            }
                        }




                    }
                }
            }
        }

       

       
       
    }
}
