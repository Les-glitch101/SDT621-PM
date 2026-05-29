using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MzansiTechContractors
{
    public class PayrollCalculator
    {
        public const double HourlyRate = 150.00;

        public double CalculateGrossPay(double hoursWorked)
        {
            return hoursWorked * HourlyRate;
        }

        public double CalculateUIF(double grossPay)
        {
            return grossPay * 0.01;
        }

        public double CalculateMembershipFee(double grossPay)
        {
            return grossPay * 0.13;
        }

        public double CalculatePAYE(double grossPay, int dependents)
        {
            return (grossPay - (grossPay * 0.0575 * dependents)) * 0.25;
        }

        public double CalculateTotalDeductions(double uif,
                                               double paye,
                                               double membership)
        {
            return uif + paye + membership;
        }

        public double CalculateNetPay(double grossPay,
                                      double totalDeductions)
        {
            return grossPay - totalDeductions;
        }
    }
}