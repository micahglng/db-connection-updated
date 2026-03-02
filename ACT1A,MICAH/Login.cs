using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ACT1A_MICAH
{
    public partial class btnLogin : Form
    {
        public btnLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //get username and password from the textbox,remove extra spaces
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            //check if usernmae or password is empty
            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password.");
                return;//stop login process/program
            }
            //call db connection string
            DBConnect db = new DBConnect();
            try
            {
                db.Open();//open database connection
                          //sql.quer tp count matching username and password
                string query = "SELECT COUNT(*) FROM users WHERE username=@username AND password=@password";

                // create MYSQL command
                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                // add parameters to prevent SQL injection
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                //excute query and get results
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count == 1)
                {
                    // if 1 record found,login successful
                    MessageBox.Show("login successful!");
                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    // No match found
                    MessageBox.Show("Invalid username or Passwrod");
                }

            }
            catch (Exception ex)
            {
                //show error message if something goes wrong
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();//close database connection

            }
        }
    }
}
