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
    public partial class deleteStudents : Form
    {
        private Form previousForm;

        public deleteStudents(Form previous)
        {
            InitializeComponent();
            previousForm = previous;
        }

        private void button1_Click(object sender, EventArgs e)
        {
              OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Users\lenovo\Documents\students.mdb;");

              try
             {
                  con.Open();

                  DialogResult result = MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete", MessageBoxButtons.YesNo);
                  if (result == DialogResult.Yes)
                  {
                     string query = "DELETE FROM students WHERE s_id = ?";
                     OleDbCommand cmd = new OleDbCommand(query, con);

                     cmd.Parameters.AddWithValue("?", textBox1.Text); // Student ID from textbox

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                 {
                     MessageBox.Show("Student record deleted successfully!");
                 }
                else
                {
                    MessageBox.Show("Delete failed. Check Student ID.");
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message);
        }
    }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            previousForm.Show();
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = Color.Red;
            button1.ForeColor = Color.White;
            button1.FlatAppearance.BorderColor = Color.DarkRed;
            button1.FlatAppearance.BorderSize = 2;
            button1.Cursor = Cursors.Hand;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.BackColor = SystemColors.Highlight;
            button1.ForeColor = Color.Black;
            button1.FlatAppearance.BorderSize = 0;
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
    

