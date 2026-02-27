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
    public partial class Reset_Password : Form
    {
        string username = Second_Code.to;
        public Reset_Password()
        {
            InitializeComponent();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {

            if (txtRestPass.Text == txtResetPassVerify.Text)
            {
                MySqlConnection con = new MySqlConnection("datasource=127.0.0.1;port=3306;username=root; password=;database=schoolmanagement;");
                MySqlCommand cmd = new MySqlCommand("Update forget_password set password = '" + txtResetPassVerify.Text + "' where username='" + username + "' ", con);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Reset successfully");
            }
            else
            {
                MessageBox.Show("the new password do not match so enter same password");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

       

      
    }
}
