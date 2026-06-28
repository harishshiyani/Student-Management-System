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
    public partial class ViewAttendance : Form
    {
        private Form  previousForm;

        public ViewAttendance(Form previous)
        {
            InitializeComponent();
            previousForm = previous;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Users\lenovo\Documents\students.mdb;");
            con.Open();

            string query = "SELECT students.s_id AS [Student ID] , students.s_fullname AS [Student Name], attendance.date_attendance AS [Date],attendance.status AS [Status] FROM attendance INNER JOIN students ON attendance.att_id = students.s_id;";
            OleDbDataAdapter da = new OleDbDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt; 
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            previousForm.Show();
        }
                                    
    }
}

