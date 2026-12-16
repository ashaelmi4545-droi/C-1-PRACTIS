using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home_Work
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void lblCopute_Click(object sender, EventArgs e)
        {
            // Check Employee Name

            if (string.IsNullOrWhiteSpace(txtEmpName.Text))

            {

                MessageBox.Show("Please Enter Employee Name");

                txtEmpName.Focus();

                return;

            }

            // Check numeric values

            decimal rate, hour, days;

            if (!decimal.TryParse(txtRateHour.Text, out rate) ||

                !decimal.TryParse(txtHourDay.Text, out hour) ||

                !decimal.TryParse(txtNoDayWork.Text, out days))

            {

                MessageBox.Show("Please Enter Valid Numbers");

                return;

            }

            if (rate <= 0 || hour <= 0 || days <= 0)

            {

                MessageBox.Show("Values Must Be Greater Than Zero");

                return;

            }

            // Calculate Gross Salary

            decimal gross = rate * hour * days;

            decimal tax = gross * 0.18m;
            decimal apartment = gross * 0.05m;

            decimal totalDeduction = tax + apartment;

            decimal netSalary = gross - totalDeduction;

            lblGSITax.Text = tax.ToString("N2");
            lblApartementRate.Text = apartment.ToString("N2");
            lblGrossSalery.Text = gross.ToString("N2");

            lblDeducation.Text = totalDeduction.ToString("N2");
            lblNetSalery .Text = netSalary.ToString("N2");
        }
    }
}
