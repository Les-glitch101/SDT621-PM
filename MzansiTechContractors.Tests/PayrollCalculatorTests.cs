namespace MzansiTechContractors.Tests
{
    [TestClass]
    public class PayrollCalculatorTests
    {
        PayrollCalculator calculator = new PayrollCalculator();

        [TestMethod]
        public void CalculateGrossPay_ShouldReturnCorrectValue()
        {
            double result = calculator.CalculateGrossPay(40);

            Assert.AreEqual(6000, result);
        }

        [TestMethod]
        public void CalculateUIF_ShouldReturnCorrectValue()
        {
            double result = calculator.CalculateUIF(6000);

            Assert.AreEqual(60, result);
        }

        [TestMethod]
        public void CalculateMembershipFee_ShouldReturnCorrectValue()
        {
            double result =
                calculator.CalculateMembershipFee(6000);

            Assert.AreEqual(780, result);
        }

        [TestMethod]
        public void CalculatePAYE_ShouldReturnCorrectValue()
        {
            double result =
                calculator.CalculatePAYE(6000, 2);

            Assert.AreEqual(1327.5, result);
        }

        [TestMethod]
        public void CalculateTotalDeductions_ShouldReturnCorrectValue()
        {
            double result =
                calculator.CalculateTotalDeductions(
                    60,
                    1327.5,
                    780);

            Assert.AreEqual(2167.5, result);
        }

        [TestMethod]
        public void CalculateNetPay_ShouldReturnCorrectValue()
        {
            double result =
                calculator.CalculateNetPay(
                    6000,
                    2167.5);

            Assert.AreEqual(3832.5, result);
        }
    }
}
