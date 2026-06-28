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
    public partial class AdminDashboard : Form
    {

        private Form previousForm;

        public AdminDashboard(Form previous)
        {
            InitializeComponent();
            previousForm = previous;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // AddnewStudents add = new AddnewStudents();
            //add.Show();

            AddnewStudents view = new AddnewStudents(this);
            view.Show();
            this.Hide();

        }

        private void ViewStudents_Click(object sender, EventArgs e)
        {
           // ViewStudents dashboard = new ViewStudents();
            //dashboard.Show();

            ViewStudents view = new ViewStudents(this);
            view.Show();
            this.Hide();
            }

        private void LogOut_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Hide();
            Application.Exit();

        }

        private void SearchStudents_Click(object sender, EventArgs e)
        {
           // UpdateStudents dashboard = new UpdateStudents();
           // dashboard.Show();

            UpdateStudents view = new UpdateStudents(this);
            view.Show();
            this.Hide();
        }

        private void UpdateStudents_Click(object sender, EventArgs e)
        {
           // UpdateStudents dashboard = new UpdateStudents();
            //dashboard.Show();

            UpdateStudents view = new UpdateStudents(this);
            view.Show();
            this.Hide();
        }

        private void DeleteStudents_Click(object sender, EventArgs e)
        {
           // deleteStudents dashboard = new deleteStudents();
            //dashboard.Show();

            deleteStudents view = new deleteStudents(this);
            view.Show();
            this.Hide();
        }

        private void Attendance_Click(object sender, EventArgs e)
        {
            AttendanceForm view = new AttendanceForm(this);
            view.Show();
            this.Hide();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(240, 240, 240);
            label2.Text = "Welcome, Admin";
            label3.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
            label4.Text = DateTime.Now.ToString("hh:mm tt");
            timer1.Start();
            ShowCounts();

        }
        private void ShowCounts()
        {

        try
        {
            OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Users\lenovo\Documents\students.mdb;");
            con.Open();

              // Total Students

              OleDbCommand cmdStudents = new OleDbCommand("SELECT COUNT(*) FROM students", con);
              lblTotalStudentsCount.Text = cmdStudents.ExecuteScalar().ToString();

             // Teachers

              OleDbCommand cmdTeachers = new OleDbCommand("SELECT COUNT(*) FROM teachers", con);
              int teacherCount = Convert.ToInt32(cmdTeachers.ExecuteScalar());
              lblTotalTeachersCount.Text = teacherCount.ToString();

              // Attendance

              OleDbCommand cmdAttendance = new OleDbCommand("SELECT COUNT(*) FROM attendance", con);
              int attendanceCount = Convert.ToInt32(cmdAttendance.ExecuteScalar());
              lblTotalAttendanceCount.Text = attendanceCount.ToString();
        }
    
    catch (Exception ex)
    {
        MessageBox.Show("Error: " + ex.Message);
    }
}
    
        private void label1_Click(object sender, EventArgs e)
        {
            label1.ForeColor = Color.White;
            label1.TextAlign = ContentAlignment.MiddleCenter;

        }

        private void AdminDashboard_Load_1(object sender, EventArgs e)
        {
            //panel1.Dock = DockStyle.Left;   // Sidebar
            //panel2.Dock = DockStyle.Top;    // Header
        }
        private void back_Click(object sender, EventArgs e)
        {

            this.Hide();
            previousForm.Show();
        }

        private void Add_Teachers_Click(object sender, EventArgs e)
        {
            Teachers view = new Teachers(this);
            view.Show();
            this.Hide();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            ViewTeachers view = new ViewTeachers(this);
            view.Show();
            this.Hide();
        }

        private void viewAttendance_Click(object sender, EventArgs e)
        {
            ViewAttendance view = new ViewAttendance(this);
            view.Show();
            this.Hide();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
            label4.Text = DateTime.Now.ToString("hh:mm tt");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void AddStudents_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;

            btn.Paint += Btn_Paint;
            btn.Invalidate();
        }

        private void AddStudents_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.ForeColor = Color.Black;

            btn.Paint -= Btn_Paint; 
            btn.Invalidate();
        }
        private void ViewStudents_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.Paint += Btn_Paint;
            btn.Invalidate();
        }

        private void ViewStudents_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.ForeColor = Color.Black;
            btn.Paint -= Btn_Paint; 
            btn.Invalidate();
        }

        private void SearchStudents_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.Paint += Btn_Paint;
            btn.Invalidate();
        }

        private void SearchStudents_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.ForeColor = Color.Black;
            btn.Paint -= Btn_Paint;
            btn.Invalidate();
        }

        private void UpdateStudents_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.Paint += Btn_Paint;
            btn.Invalidate();
        }

        private void UpdateStudents_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.ForeColor = Color.Black;
            btn.Paint -= Btn_Paint;
            btn.Invalidate();
        }

        private void DeleteStudents_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.Paint += Btn_Paint;
            btn.Invalidate();
        }

        private void DeleteStudents_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.ForeColor = Color.Black;
            btn.Paint -= Btn_Paint;
            btn.Invalidate();
        }

        private void Attendance_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.Paint += Btn_Paint;
            btn.Invalidate();
        }

        private void Attendance_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.ForeColor = Color.Black;
            btn.Paint -= Btn_Paint;
            btn.Invalidate();
        }

        private void Add_Teachers_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.Paint += Btn_Paint;
            btn.Invalidate();
        }

        private void Add_Teachers_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.ForeColor = Color.Black;
            btn.Paint -= Btn_Paint;
            btn.Invalidate();
        }

        private void View_Teachers_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.Paint += Btn_Paint;
            btn.Invalidate();
        }

        private void View_Teachers_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.ForeColor = Color.Black;
            btn.Paint -= Btn_Paint;
            btn.Invalidate();
        }

        private void viewAttendance_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.Paint += Btn_Paint;
            btn.Invalidate();
        }

        private void viewAttendance_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.ForeColor = Color.Black;
            btn.Paint -= Btn_Paint;
            btn.Invalidate();
        }

        private void back_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.Paint += Btn_Paint;
            btn.Invalidate();
        }

        private void back_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.ForeColor = Color.Black;
            btn.Paint -= Btn_Paint;
            btn.Invalidate();
        }
        private void Btn_Paint(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;
            using (System.Drawing.Drawing2D.LinearGradientBrush brush =
            new System.Drawing.Drawing2D.LinearGradientBrush(
            btn.ClientRectangle, Color.Red, Color.MidnightBlue, 45F))
            {
                e.Graphics.FillRectangle(brush, btn.ClientRectangle);
                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, btn.ClientRectangle,
                Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void LogOut_MouseEnter(object sender, EventArgs e)
        {
            LogOut.BackColor = Color.Red;
            LogOut.ForeColor = Color.White;
            LogOut.Cursor = Cursors.Hand;
        }

        private void LogOut_MouseLeave(object sender, EventArgs e)
        {
            LogOut.BackColor = Color.LightGray;  
            LogOut.ForeColor = Color.Black;
            LogOut.Cursor = Cursors.Default;
        }
        }
    }

