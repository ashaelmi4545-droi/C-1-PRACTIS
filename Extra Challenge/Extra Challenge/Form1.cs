using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Extra_Challenge
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }



        // 1. Validate Employee Name
        private bool ValidateEmployeeName(string name)
        {
            name = name.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Employee name cannot be empty.");
                return false;
            }

            if (name.Length < 3)
            {
                MessageBox.Show("Name must contain at least 3 characters.");
                return false;
            }

            if (!char.IsUpper(name[0]))
            {
                MessageBox.Show("First letter must be uppercase.");
                return false;
            }

            foreach (char c in name)
            {
                if (!char.IsLetter(c) && c != ' ')
                {
                    MessageBox.Show("Name must contain letters only.");
                    return false;
                }
            }

            return true;
        }

        // 2. Validate Salary
        private bool ValidateSalary(int basicSalary,
                                    int overtimeHours,
                                    int bonus)
        {
            if (basicSalary <= 0)
            {
                MessageBox.Show("Basic salary must be greater than 0.");
                return false;
            }

            if (overtimeHours < 0 || overtimeHours > 100)
            {
                MessageBox.Show("Overtime must be between 0 and 100.");
                return false;
            }

            if (bonus < 0 || bonus > 10000)
            {
                MessageBox.Show("Bonus must be between 0 and 10000.");
                return false;
            }

            return true;
        }

        // 3. Calculate Overtime Payment
        int OvertimePayment;
        private int CalculateOvertimePayment(int overtimeHours)
        {
            return overtimeHours * 15;
        }

        // 4. Calculate Gross Salary
        private int CalculateGrossSalary(int basicSalary,
                                         int overtimePayment,
                                         int bonus)
        {
            return basicSalary + overtimePayment + bonus;
        }

        // 5. Calculate Tax
        private double CalculateTax(double grossSalary)
        {
            return grossSalary * 0.05;
        }

        // 6. Calculate Net Salary
        private double CalculateNetSalary(double grossSalary,
                                          double tax)
        {
            return grossSalary - tax;
        }

        // 7. Display Results
        private void DisplayResult(double grossSalary,
                                   double tax,
                                   double netSalary)
        {
            lblGarossSalary.Text = grossSalary.ToString("N2");
            lblTax.Text = tax.ToString("N2");
            lblNetSalary.Text = netSalary.ToString("N2");
        }

        // 8. Extra Challenge: Ref and Default Argument
        private void AddBonus(ref int salary, int bonus = 100)
        {
            salary = salary + bonus;
        }

        // 9. Compute Button
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // Read Employee Name
                string employeeName = txtEmpName.Text.Trim();

                // Validate Name
                if (!ValidateEmployeeName(employeeName))
                {
                    return;
                }

                // Read Inputs
                int basicSalary = int.Parse(txtBasicSalary.Text);
                int overtimeHours = int.Parse(txtOvertimeHours.Text);
                int bonus = int.Parse(txtBonus.Text);

                // Validate Salary
                if (!ValidateSalary(basicSalary, overtimeHours, bonus))
                {
                    return;
                }

                // Calculate Overtime Payment
                int overtimePayment =
                    CalculateOvertimePayment(overtimeHours);

                // Add Bonus using ref
                AddBonus(ref basicSalary, bonus);

                // Calculate Gross Salary
                int grossSalary =
                    CalculateGrossSalary(basicSalary, overtimePayment, 0);

                // Calculate Tax
                double tax = CalculateTax(grossSalary);

                // Calculate Net Salary
                double netSalary =
                    CalculateNetSalary(grossSalary, tax);
                // Display Results
                DisplayResult(grossSalary, tax, netSalary);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values.");
            }
            catch (OverflowException)
            {
                MessageBox.Show("Number is too large.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}






