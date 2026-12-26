
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Assement
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //create variable to store connstring
        string connstring = @"Data Source=DESKTOP-EAKGH34\SQLEXPRESS;Initial Catalog= Assement;Integrated Security=True;TrustServerCertificate=True";
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnread_Click(object sender, EventArgs e)
        {
            //prepare the sql connection
            SqlConnection cnn = new SqlConnection(connstring);
            cnn.Open();

            // prapere query = read all student
            string query = "select *from students";

            // load data source to sql data adapter
            SqlDataAdapter da = new SqlDataAdapter(query, cnn);

            // create obljebt dataset or data table 
            DataTable dt = new DataTable();

            //fill data to datatable using fill method
            da.Fill(dt);
            // disply data into grid view
            dataGridView1.DataSource = dt;
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            SqlConnection cnn = new SqlConnection(connstring);

            cnn.Open();

            string query = "INSERT INTO Students " +
"(StudentID, StudentName, Department, StudentAge, StudentMobile) " +
"VALUES (@id, @name, @department, @age, @mobile)";

            SqlCommand cmd = new SqlCommand(query, cnn);

            cmd.Parameters.AddWithValue("@id", txtID.Text);
            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@age", txtAge.Text);
            cmd.Parameters.AddWithValue("@mobile", txtMobile.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Xogta waa la kaydiyey");

            cnn.Close();
        }
    }
}