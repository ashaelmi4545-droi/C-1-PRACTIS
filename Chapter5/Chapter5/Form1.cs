using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chapter5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lbldisplay_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void btncaculateresult_Click(object sender, EventArgs e)
        {
            // create varioable 
            string name;
            double programming, Database, Networking;
            // reading name
            name = txtstudentname.Text.Trim();
            //checkiing validation names is empty
            if (name == "")
            {
                MessageBox.Show("please enteer Student name");
                return;


            }
            // Checking numbers
            if (name.Any(char.IsDigit))
            {
                MessageBox.Show("name must not contain numbers! ");
                txtstudentname.Focus();
                return;
            }
            if (!char.IsUpper(name[0]))
            {
                MessageBox.Show("The first Letter must be uppercase!");
                txtstudentname.Focus();
                return;
            }
            try
            {
                // Read marks
                programming = double.Parse(txtprogramingmarks.Text);
                Database = double.Parse(txtdatabasemarks.Text);
                Networking = double.Parse(txtnetworkingmarks.Text);

                // Check marks (0–100)
                if (!validateMarks(programming, Database, Networking))
                {
                    MessageBox.Show("Marks must be between 0 and 100");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show("Marks must be numbers only");
                return;
            }

            // Calculate total and average
            double total = programming + Database + Networking;
            double average = total / 3;

            string grade;
            if (average >= 80)
                grade = "A";
            else if (average >= 70)
                grade = "B";
            else if (average >= 60)
                grade = "C";
            else if (average >= 50)
                grade = "D";
            else
                grade = "F";

            string status = average >= 50 ? "Pass" : "Fail";

            // Ku muuji natiijooyinka TextBox-yada ku jira design-ka
            lbltotalmarks .Text = total.ToString("F2");
            lblaverage.Text = average.ToString("F2");
            lblgrade.Text = grade;
            lblresultmarks.Text = status;
        }
        public bool validateMarks(double P, double D, double N)
        {
            // Each mark must be between 0 and 100
            if (P >= 0 && P <= 100 &&
                D >= 0 && D <= 100 &&
                N >= 0 && N <= 100)
            {
                return true;
            }

            return false;

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
    }










