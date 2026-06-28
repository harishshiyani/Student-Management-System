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
    public partial class Teachers : Form
    {
        private Form previousForm;

        public Teachers(Form previous)
        {
            InitializeComponent();
            previousForm = previous;
        }

        private void Teachers_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
          /*  if (textBox2.Text == "" || comboBox1.Text == "" || textBox3.Text == "" || comboBox2.Text == "" || textBox4.Text == "" || textBox5.Text == "" || textBox6.Text == "")
            {
                MessageBox.Show("Please fill all required fields!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
             try
    {
        OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Users\lenovo\Documents\students.mdb;");
        
        
        {
            string query = "INSERT INTO Teachers (t_fullname,t_gender,t_qualification,t_email,t_number,t_address,t_salary) " +
                           "VALUES (?, ?, ?, ?, ?, ?, ?)";
            OleDbCommand cmd = new OleDbCommand(query, con);

           // cmd.Parameters.AddWithValue("?", textBox1.Text.Trim());
            cmd.Parameters.AddWithValue("?", textBox2.Text.Trim());
            cmd.Parameters.AddWithValue("?", comboBox1.Text.Trim());
            cmd.Parameters.AddWithValue("?", comboBox2.Text.Trim());
            cmd.Parameters.AddWithValue("?", textBox3.Text.Trim());
            cmd.Parameters.AddWithValue("?", textBox4.Text.Trim());
            cmd.Parameters.AddWithValue("?", textBox5.Text.Trim());
            cmd.Parameters.AddWithValue("?", textBox6.Text.Trim());

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Teacher added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show("Error: " + ex.Message);
    }   */

    string fullName = textBox2.Text.Trim();
    string gender = comboBox1.Text.Trim();
    string qualification = comboBox2.Text.Trim();
    string email = textBox3.Text.Trim();
    string number = textBox4.Text.Trim();
    string address = textBox5.Text.Trim();
    string salary = textBox6.Text.Trim();
    decimal salaryvalue;
   

    // Full Name Validation

    if (string.IsNullOrEmpty(fullName) || fullName.Length < 3 || !System.Text.RegularExpressions.Regex.IsMatch(fullName, @"^[a-zA-Z\s]+$"))
    {
        MessageBox.Show("Please enter a valid Full Name (only alphabets).");
        textBox2.Focus();
        return;
    }

    // Gender Validation

    if (string.IsNullOrEmpty(gender))
    {
        MessageBox.Show("Please select Gender.");
        comboBox1.Focus();
        return;
    }

    // Qualification Validation

    if (string.IsNullOrEmpty(qualification))
    {
        MessageBox.Show("Please select Qualification.");
        comboBox2.Focus();
        return;
    }

    // Email Validation

    if (string.IsNullOrEmpty(email) || !System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
    {
        MessageBox.Show("Please enter a valid Email.");
        textBox3.Focus();
        return;
    }

    // Phone Number Validation

    if (string.IsNullOrWhiteSpace(textBox4.Text))
    {
        MessageBox.Show("Please enter Mobile Number!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        textBox4.Focus();
        return;
    }
    if (!System.Text.RegularExpressions.Regex.IsMatch(textBox4.Text, @"^\d{10}$"))
    {
        MessageBox.Show("Mobile Number must be exactly 10 digits !", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        textBox4.Focus();
        return;
    }
    // Address Validation

    if (string.IsNullOrEmpty(address) || address.Length < 5)
    {
        MessageBox.Show("Please enter a valid Address (min 10 characters).");
        textBox5.Focus();
        return;
    }

    // Salary Validation

    if (string.IsNullOrEmpty(textBox6.Text.Trim()))
    {
        MessageBox.Show("Please enter Salary.");
        textBox6.Focus();
        return;
    }
    if (!decimal.TryParse(textBox6.Text.Trim(), out salaryvalue))
    {
        MessageBox.Show("Salary must be a numeric value.");
        textBox6.Focus();
        return;
    }
    if (salaryvalue <= 0)
    {
        MessageBox.Show("Salary cannot be zero or negative.");
        textBox6.Focus();
        return;
    }

    if (salaryvalue > 1000000)
    {
        MessageBox.Show("Salary value is too high. Please enter a reasonable amount.");
        textBox6.Focus();
        return;
    }

    try
    {
        OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Users\lenovo\Documents\students.mdb;");


        {
            string query = "INSERT INTO Teachers (t_fullname,t_gender,t_qualification,t_email,t_number,t_address,t_salary) " +
                           "VALUES (?, ?, ?, ?, ?, ?, ?)";
            OleDbCommand cmd = new OleDbCommand(query, con);

            // cmd.Parameters.AddWithValue("?", textBox1.Text.Trim());
            cmd.Parameters.AddWithValue("?", textBox2.Text.Trim());
            cmd.Parameters.AddWithValue("?", comboBox1.Text.Trim());
            cmd.Parameters.AddWithValue("?", comboBox2.Text.Trim());
            cmd.Parameters.AddWithValue("?", textBox3.Text.Trim());
            cmd.Parameters.AddWithValue("?", textBox4.Text.Trim());
            cmd.Parameters.AddWithValue("?", textBox5.Text.Trim());
            cmd.Parameters.AddWithValue("?", textBox6.Text.Trim());

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Teacher added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show("Error: " + ex.Message);
    }
}
        private void button3_Click(object sender, EventArgs e)
        {
           // textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            previousForm.Show();
        }
        private void ClearFields()
        {
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();

            // Set focus back to the first field

            textBox2.Focus();
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Ignore the character
            }
        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Ignore the character
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = Color.SeaGreen;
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

        private void button3_MouseEnter(object sender, EventArgs e)
        {
            button3.BackColor = Color.Goldenrod;
            button3.ForeColor = Color.White;
            button3.Cursor = Cursors.Hand;
        }

        private void button3_MouseLeave(object sender, EventArgs e)
        {
            button3.BackColor = SystemColors.Highlight;
            button3.ForeColor = Color.Black;
        }

        private void button2_MouseEnter(object sender, EventArgs e)
        {
            button2.BackColor = Color.SteelBlue;
            button2.ForeColor = Color.White;
            button2.Cursor = Cursors.Hand;
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            button2.BackColor = SystemColors.Highlight;
            button2.ForeColor = Color.Black;
        }
    }
}

