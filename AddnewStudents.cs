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
    public partial class AddnewStudents : Form
    {
        private Form previousForm;

        public AddnewStudents(Form previous)
        {
            InitializeComponent();
            previousForm = previous;
        }

        private void button1_Click(object sender, EventArgs e)
        {
     /*      if (textBox1.Text == "" || textBox2.Text == "" || comboBox1.Text == "" || textBox3.Text == "" || comboBox2.Text == "" || richTextBox1.Text== "")
    {
        MessageBox.Show("Please fill all required fields!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    } */

            // validation coding 

     // Full Name validation

    if (string.IsNullOrWhiteSpace(textBox1.Text))
    {
        MessageBox.Show("Please enter Full Name!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        textBox1.Focus();
        return;
    }

    // Roll No validation

    if (string.IsNullOrWhiteSpace(textBox2.Text))
    {
        MessageBox.Show("Please enter Roll No!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        textBox2.Focus();
        return;
    }

    // Gender validation

    if (comboBox1.SelectedItem == null)
    {
        MessageBox.Show("Please select Gender!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        comboBox1.Focus();
        return;
    }

    // DOB validation (No future date & age check)

    DateTime dob = dateTimePicker1.Value;
    if (dob.Date >= DateTime.Now.Date)
    {
        MessageBox.Show("Date of Birth cannot be today or future date!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        dateTimePicker1.Focus();
        return;
    }

    int age = DateTime.Now.Year - dob.Year;
    if (dob > DateTime.Now.AddYears(-age)) age--;

    if (age < 20)
    {
        MessageBox.Show("Student must be at least 20 years old!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        dateTimePicker1.Focus();
        return;
    }
    if (age > 100)
    {
        MessageBox.Show("Age cannot be more than 100 years!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        dateTimePicker1.Focus();
        return;
    }

    // Course validation

    if (comboBox2.SelectedItem == null)
    {
        MessageBox.Show("Please select Course!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        comboBox2.Focus();
        return;
    }

    // Mobile validation

    if (string.IsNullOrWhiteSpace(textBox3.Text))
    {
        MessageBox.Show("Please enter Mobile Number!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        textBox3.Focus();
        return;
    }
    else if (!System.Text.RegularExpressions.Regex.IsMatch(textBox3.Text, @"^\d{10}$"))
    {
        MessageBox.Show("Mobile Number must be exactly 10 digits!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        textBox3.Focus();
        return;
    }

    // Address validation

    if (string.IsNullOrWhiteSpace(richTextBox1.Text))
    {
        MessageBox.Show("Please enter Address!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        richTextBox1.Focus();
        return;
    }

    
    MessageBox.Show("Student added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
           
    try
    {
        OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Users\lenovo\Documents\students.mdb;");
        
        
        {
            string query = "INSERT INTO students (s_fullname, s_rollno, s_gender, s_dob, s_course, s_mobile, s_address) " +
                           "VALUES (?, ?, ?, ?, ?, ?, ?)";
            OleDbCommand cmd = new OleDbCommand(query, con);

            cmd.Parameters.AddWithValue("?", textBox1.Text.Trim());
            cmd.Parameters.AddWithValue("?", textBox2.Text.Trim());
            cmd.Parameters.AddWithValue("?", comboBox1.Text.Trim());
            cmd.Parameters.AddWithValue("?", dateTimePicker1.Value.ToShortDateString());
            cmd.Parameters.AddWithValue("?", textBox3.Text.Trim());
            cmd.Parameters.AddWithValue("?", textBox3.Text.Trim());
            cmd.Parameters.AddWithValue("?", richTextBox1.Text.Trim());

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

          //  MessageBox.Show("Student added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show("Error: " + ex.Message);
    }
   

}
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Today;
            comboBox2.SelectedIndex = -1;
            textBox3.Clear();
            richTextBox1.Clear();
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            previousForm.Show();

        }
        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Today;
            comboBox2.SelectedIndex = -1;
            textBox3.Clear();
            richTextBox1.Clear();

            // Set focus back to the first field

            textBox1.Focus();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void AddnewStudents_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Ignore the character
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true; 
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Ignore the character
            }
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = Color.SeaGreen;
            button1.ForeColor = Color.White;
        }
        private void button1_MouseLeave_1(object sender, EventArgs e)
        {
            button1.BackColor = SystemColors.Highlight;
            button1.ForeColor = Color.Black;
        }

        private void button3_MouseEnter(object sender, EventArgs e)
        {
            button3.BackColor = Color.DodgerBlue;
            button3.ForeColor = Color.White;

        }

        private void button3_MouseLeave(object sender, EventArgs e)
        {
            button3.BackColor = SystemColors.Highlight;
            button3.ForeColor = Color.Black;
        }

        private void button2_MouseEnter(object sender, EventArgs e)
        {
            button2.BackColor = Color.OrangeRed;
            button2.ForeColor = Color.White;
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            button2.BackColor = SystemColors.Highlight;
            button2.ForeColor = Color.Black;
        }

        }
    }
