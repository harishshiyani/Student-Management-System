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
    public partial class UpdateStudents : Form
    {
        private Form previousForm;

        public UpdateStudents(Form previous)
        {
            InitializeComponent();
            previousForm = previous;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
             OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Users\lenovo\Documents\students.mdb;");
             con.Open();
             string query = "SELECT * FROM students WHERE s_id=?";
             OleDbCommand cmd = new OleDbCommand(query, con);
             cmd.Parameters.AddWithValue("?", textBox1.Text);
             OleDbDataReader dr = cmd.ExecuteReader();
             if (dr.Read())
             {
               textBox2.Text = dr["s_fullname"].ToString();
              textBox3.Text = dr["s_rollno"].ToString();
              comboBox1.Text=dr["s_gender"].ToString();
             dateTimePicker1.Value = Convert.ToDateTime(dr["s_dob"]);
             comboBox2.Text = dr["s_course"].ToString();
             textBox4.Text = dr["s_mobile"].ToString();
             richTextBox1.Text = dr["s_address"].ToString();
              }   
             else
              {
                   MessageBox.Show("Student not found !");
              }
            con.Close();
    }   

        private void button3_Click_1(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox2.Clear();
            textBox3.Clear();
            comboBox1.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Today;
            comboBox2.SelectedIndex = -1;
            textBox4.Clear();
            richTextBox1.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        /*    if (textBox1.Text == "" || textBox2.Text == "" || comboBox1.Text == "" || textBox3.Text == "" || comboBox2.Text == "" || richTextBox1.Text == "")
            {
                MessageBox.Show("Please fill all required fields!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        */

    int studentID;
    int rollNo;
    string fullName = textBox2.Text.Trim();
    string gender = comboBox1.Text.Trim();
    DateTime dob = dateTimePicker1.Value;
    string course = comboBox2.Text.Trim();
    string contact = textBox4.Text.Trim();
    string address = richTextBox1.Text.Trim();

    // Student ID Validation

    if (string.IsNullOrEmpty(textBox1.Text.Trim()) || !int.TryParse(textBox1.Text.Trim(), out studentID) || studentID <= 0)
    {
        MessageBox.Show("Please enter a valid Student ID.");
        textBox1.Focus();
        return;
    }

    // Full Name Validation

    if (string.IsNullOrEmpty(fullName) || fullName.Length < 3 || !System.Text.RegularExpressions.Regex.IsMatch(fullName, @"^[a-zA-Z\s]+$"))
    {
        MessageBox.Show("Please enter a valid Full Name (alphabets only).");
        textBox2.Focus();
        return;
    }

    // Roll No Validation

    if (string.IsNullOrEmpty(textBox3.Text.Trim()) || !int.TryParse(textBox3.Text.Trim(), out rollNo) || rollNo <= 0)
    {
        MessageBox.Show("Please enter a valid Roll No.");
        textBox3.Focus();
        return;
    }

    // Gender Validation

    if (string.IsNullOrEmpty(gender))
    {
        MessageBox.Show("Please select Gender.");
        comboBox1.Focus();
        return;
    }

    // DOB Validation

    if (dob > DateTime.Now)
    {
        MessageBox.Show("Date of Birth cannot be a future date.");
        dateTimePicker1.Focus();
        return;
    }
    if (DateTime.Now.Year - dob.Year < 5)
    {
        MessageBox.Show("Student age must be at least 5 years.");
        dateTimePicker1.Focus();
        return;
    }

    // Course Validation

    if (string.IsNullOrEmpty(course))
    {
        MessageBox.Show("Please select a Course.");
        comboBox2.Focus();
        return;
    }

    // Contact Validation

    if (string.IsNullOrEmpty(contact) || !System.Text.RegularExpressions.Regex.IsMatch(contact, @"^\d{10}$"))
    {
        MessageBox.Show("Please enter a valid 10-digit Contact Number.");
        textBox4.Focus();
        return;
    }

    // Address Validation

    if (string.IsNullOrEmpty(address) || address.Length < 5)
    {
        MessageBox.Show("Please enter a valid Address (min 5 characters).");
        richTextBox1.Focus();
        return;
    }

             OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Users\lenovo\Documents\students.mdb;");
             string query = "UPDATE students SET s_fullname=?, s_rollno=?, s_gender=?, s_dob=?, s_course=?, s_mobile=?, s_address=? WHERE s_id=?";
             OleDbCommand cmd = new OleDbCommand(query, con);

        cmd.Parameters.AddWithValue("?", textBox2.Text.Trim());
        cmd.Parameters.AddWithValue("?", textBox3.Text.Trim());
        cmd.Parameters.AddWithValue("?", comboBox1.Text.Trim());
        cmd.Parameters.AddWithValue("?", dateTimePicker1.Value.ToShortDateString());
        cmd.Parameters.AddWithValue("?", comboBox2.Text.Trim());
        cmd.Parameters.AddWithValue("?", textBox4.Text.Trim());
        cmd.Parameters.AddWithValue("?", richTextBox1.Text.Trim());
        cmd.Parameters.AddWithValue("?", textBox1.Text.Trim());
  
        con.Open();
        int result = cmd.ExecuteNonQuery();
        con.Close();

        if (result > 0)
        {
            MessageBox.Show("Student details updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
        }
        else
        {
            MessageBox.Show("Update failed. Make sure the student ID is correct.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        textBox1.Clear();
        textBox2.Clear();
        textBox2.Clear();
        textBox3.Clear();
        comboBox1.SelectedIndex = -1;
        dateTimePicker1.Value = DateTime.Today;
        comboBox2.SelectedIndex = -1;
        textBox4.Clear();
        richTextBox1.Clear();
    }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            previousForm.Show();
        }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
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

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Ignore the character
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Ignore the character
            }
        }
    }
}


        
   

        
    
