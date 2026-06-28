using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace main_page
{
    public partial class ForgotPassword : Form
    {
            OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Users\lenovo\Documents\students.mdb;");
            
        public ForgotPassword()
        {
            InitializeComponent();
             label3.Visible = false;
            textBox2.Visible = false;
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string newPassword = textBox2.Text.Trim();
            

            //if username is found


            if (label3.Visible == false)
            {
                try
                {
                    con.Open();
                    OleDbCommand cmd = new OleDbCommand("SELECT COUNT(*) FROM admin WHERE a_username=@uname", con);
                    cmd.Parameters.AddWithValue("@uname", username);
                    int count = (int)cmd.ExecuteScalar();
                    con.Close();

                    if (count > 0)
                    {
                        label3.Visible = true;
                        textBox2.Visible = true;
                 
                        MessageBox.Show("Username found. Now enter new password.");
                    }
                    else
                    {
                        MessageBox.Show("Username not found!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                    con.Close();
                }
            }
            else
            {
                //Update password

                if (string.IsNullOrEmpty(newPassword))
                {
                    MessageBox.Show("Please enter a new password.");
                    return;
                }

                try
                {
                    con.Open();
                    OleDbCommand updateCmd = new OleDbCommand("UPDATE admin SET a_password=@pass WHERE a_username=@uname", con);
                    updateCmd.Parameters.AddWithValue("@pass", newPassword);
                    updateCmd.Parameters.AddWithValue("@uname", username);
                    int updated = updateCmd.ExecuteNonQuery();
                    con.Close();

                    if (updated > 0)
                    {
                        MessageBox.Show("Password updated successfully!");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update password ! ", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                    con.Close();
                }
            }
        }    
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox2.PasswordChar = '\0'; // Show text
              //  textBox3.PasswordChar = '\0';
            }
            else
            {
                textBox2.PasswordChar = '*';  // Hide text
              //  textBox3.PasswordChar = '*';
            }
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = Color.MediumSeaGreen; 
            button1.ForeColor = Color.White;           
            button1.FlatAppearance.BorderColor = Color.DarkGreen;
            button1.FlatAppearance.BorderSize = 2;
            button1.Cursor = Cursors.Hand;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.BackColor = SystemColors.Highlight;  
            button1.ForeColor = Color.Black;      
            button1.FlatAppearance.BorderSize = 0;
        }
    }
}
            
             

        
    
