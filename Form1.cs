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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();
            string role = comboBox1.SelectedItem != null ? comboBox1.SelectedItem.ToString() : "";  // select role

            if (string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Please select a role (Admin or Teacher) !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if(string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Please enter Username!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }
            else if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter Password!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }

            // MS Access connection

            OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Users\lenovo\Documents\students.mdb;");

            try
            {
                con.Open();

                string query = "";
                if (role == "Admin")
                {
                    query = "SELECT COUNT(*) FROM Admin WHERE a_username=@uname AND a_password=@pass";
                }
                else if (role == "Teacher")
                {
                    query = "SELECT COUNT(*) FROM Teachers_Login WHERE t_username=@uname AND t_password=@pass";
                }

                OleDbCommand cmd = new OleDbCommand(query, con);
                cmd.Parameters.AddWithValue("@uname", username);
                cmd.Parameters.AddWithValue("@pass", password);

                int count = (int)cmd.ExecuteScalar();

                con.Close();

                if (count > 0)
                {
                    if (role == "Admin")
                    {
                        AdminDashboard dashboard = new AdminDashboard(this);
                        dashboard.Show();
                    }
                    else if (role == "Teacher")
                    {
                        AttendanceForm teacherDashboard = new AttendanceForm(this);
                        teacherDashboard.Show();
                       
                    }
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password !", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox1.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
}

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ForgotPassword forgot = new ForgotPassword();
            forgot.Show();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Admin");
            comboBox1.Items.Add("Teacher");
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox2.PasswordChar = '\0'; // Show text
                
            }
            else
            {
                textBox2.PasswordChar = '*';  // Hide text
               
            }
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = SystemColors.Highlight;
            button1.Size = new Size(button1.Width + 6, button1.Height + 4);
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.BackColor = SystemColors.Highlight;
            button1.Size = new Size(button1.Width - 6, button1.Height - 4);
        }
    }
}
