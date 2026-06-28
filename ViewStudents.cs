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
    public partial class ViewStudents : Form
    {
        private Form previousForm;

        public ViewStudents(Form previous)
        {
            InitializeComponent();
            previousForm = previous;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Users\lenovo\Documents\students.mdb;");
            con.Open();

            string query = "SELECT * FROM Students";
            OleDbDataAdapter adapter = new OleDbDataAdapter(query, con);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
            dataGridView1.DefaultCellStyle.Font = new Font("segoe UI", 10, FontStyle.Regular);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            previousForm.Show();
            
        }

        private void ViewStudents_Load(object sender, EventArgs e)
        {

        }

        private void button2_MouseEnter(object sender, EventArgs e)
        {
            button2.BackColor = Color.DodgerBlue;
            button2.ForeColor = Color.White;
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            button2.BackColor = SystemColors.Highlight;
            button2.ForeColor = Color.Black;
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = Color.MediumSeaGreen;
            button1.ForeColor = Color.White;
            button1.FlatAppearance.BorderSize = 2;
            button1.FlatAppearance.BorderColor = Color.White;
            button1.Cursor = Cursors.Hand;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.BackColor = SystemColors.Highlight;
            button1.ForeColor = Color.Black;
            button1.FlatAppearance.BorderSize = 0;
            button1.Cursor = Cursors.Default;
        }
    }
}
