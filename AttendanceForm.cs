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
    public partial class AttendanceForm : Form
    {
        private Form previousForm;

        public AttendanceForm(Form previous)
        {
            InitializeComponent();
            previousForm = previous;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            // Validation Coding
            DateTime attendanceDate = dateTimePicker1.Value;
            if (attendanceDate.Year != 2025)
            {
                MessageBox.Show("Please Enter Valid Year !", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateTimePicker1.Focus();
                return;
            }

          /*  DateTime attendanceDate = dateTimePicker1.Value;
            if (attendanceDate.Date > DateTime.Now.Date && attendanceDate.Year > DateTime.Now.Year)
            {
                MessageBox.Show("Attendance date cannot be a future date!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateTimePicker1.Focus();
                return;
            } */

             OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Users\lenovo\Documents\students.mdb;");
            con.Open();
            
     DateTime selectedDate = dateTimePicker1.Value.Date;
        
    try
    {
        foreach (DataGridViewRow row in dataGridView1.Rows)
        {
            if (row.IsNewRow) continue;

            string studentId = row.Cells["StudentID"].Value.ToString();
            string fullName = row.Cells["FullName"].Value.ToString();
            string status = row.Cells["Status"].Value.ToString();

            if (string.IsNullOrEmpty(status)) continue;

            OleDbCommand checkCmd = new OleDbCommand("SELECT COUNT(*) FROM attendance WHERE att_id = ? AND date_attendance = ?", con);
            checkCmd.Parameters.AddWithValue("?", studentId);
            checkCmd.Parameters.AddWithValue("?", selectedDate);
            int alreadySubmitted = (int)checkCmd.ExecuteScalar();

            if (alreadySubmitted > 0)
            {
                MessageBox.Show("Today's attendance is already submitted.");
                return; 
            }
            else
            {
                OleDbCommand insertCmd = new OleDbCommand("INSERT INTO attendance (att_id, full_name, date_attendance, status) VALUES (?, ?, ?, ?)", con);
                insertCmd.Parameters.AddWithValue("?", studentId);
                insertCmd.Parameters.AddWithValue("?", fullName);
                insertCmd.Parameters.AddWithValue("?", selectedDate);
                insertCmd.Parameters.AddWithValue("?", status);
                insertCmd.ExecuteNonQuery();
            }
        }

        MessageBox.Show("Attendance saved successfully.");
    }
    catch (Exception ex)
    {
        MessageBox.Show("Error: " + ex.Message);
    }
    finally
    {
        con.Close();
    }
}
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadStudents(); // Reset DataGridView to default "Present" status

        }

        private void AttendanceForm_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Today;      
            InitializeGridViewColumns();                 
            LoadStudents();    
        }
        private void InitializeGridViewColumns()
        {
            dataGridView1.Columns.Clear();

            DataGridViewTextBoxColumn col1 = new DataGridViewTextBoxColumn();
            col1.Name = "StudentID";
            col1.HeaderText = "Student ID";
            col1.ReadOnly = true;

            DataGridViewTextBoxColumn col2 = new DataGridViewTextBoxColumn();
            col2.Name = "FullName";
            col2.HeaderText = "Student Name";
            col2.ReadOnly = true;

            DataGridViewComboBoxColumn col3 = new DataGridViewComboBoxColumn();
            col3.Name = "Status";
            col3.HeaderText = "Status";
            col3.Items.AddRange("Present", "Absent");

            dataGridView1.Columns.Add(col1);
            dataGridView1.Columns.Add(col2);
            dataGridView1.Columns.Add(col3);
        }
        private void LoadStudents()
        {
            OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Users\lenovo\Documents\students.mdb;");
            con.Open();
            try
            {
                OleDbDataAdapter da = new OleDbDataAdapter("SELECT s_id, s_fullname FROM students", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.Rows.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    int idx = dataGridView1.Rows.Add();
                    dataGridView1.Rows[idx].Cells["StudentID"].Value = row["s_id"];
                    dataGridView1.Rows[idx].Cells["FullName"].Value = row["s_fullname"];
                    dataGridView1.Rows[idx].Cells["Status"].Value = "Present";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            previousForm.Show();
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = Color.Green; 
            button1.ForeColor = Color.White;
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
            button3.BackColor = Color.IndianRed;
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
            button2.BackColor = Color.Goldenrod;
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
   

    

