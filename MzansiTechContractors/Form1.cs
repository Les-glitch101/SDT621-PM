using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MzansiTechContractors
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

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Validation variables
            double hoursWorked;
            int dependents;

            // Validate contractor name
            if (string.IsNullOrWhiteSpace(txtContractorName.Text))
            {
                MessageBox.Show("Please enter contractor name.");
                return;
            }

            // Validate hours worked
            if (!double.TryParse(txtHoursWorked.Text, out hoursWorked))
            {
                MessageBox.Show("Please enter valid numeric hours worked.");
                return;
            }

            if (hoursWorked < 0)
            {
                MessageBox.Show("Hours worked cannot be negative.");
                return;
            }

            // Validate dependents
            if (!int.TryParse(txtDependents.Text, out dependents))
            {
                MessageBox.Show("Please enter valid numeric dependents.");
                return;
            }

            if (dependents < 0 || dependents > 10)
            {
                MessageBox.Show("Dependents must be between 0 and 10.");
                return;
            }

            // Create calculator object
            PayrollCalculator calculator = new PayrollCalculator();

            // Perform calculations
            double grossPay = calculator.CalculateGrossPay(hoursWorked);

            double uif = calculator.CalculateUIF(grossPay);

            double membershipFee =
                calculator.CalculateMembershipFee(grossPay);

            double paye =
                calculator.CalculatePAYE(grossPay, dependents);

            double totalDeductions =
                calculator.CalculateTotalDeductions(
                    uif,
                    paye,
                    membershipFee);

            double netPay =
                calculator.CalculateNetPay(
                    grossPay,
                    totalDeductions);

            // Display outputs
            txtGrossPay.Text = grossPay.ToString("C");

            txtPayDeduct.Text = paye.ToString("C");

            txtUIF.Text = uif.ToString("C");

            txtMembershipFee.Text =
                membershipFee.ToString("C");

            txtTotalDeductions.Text =
                totalDeductions.ToString("C");

            txtNetPay.Text = netPay.ToString("C");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtContractorName.Clear();
            txtHoursWorked.Clear();
            txtDependents.Clear();

            txtGrossPay.Clear();
            txtPayDeduct.Clear();
            txtUIF.Clear();
            txtMembershipFee.Clear();
            txtTotalDeductions.Clear();
            txtNetPay.Clear();

            txtContractorName.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
