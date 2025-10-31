using ArithematicLib;

namespace XunitTestArithematicOps
{
    public class UnitTest1
    {
        [Fact]
        public void Addition_Returns_CorrectSum()
        {
            ArithematicOperations operations = new ArithematicOperations();
            int result = operations.SumOfTwoNumbers(2, 3);
            Assert.Equal(5, result);
        }
        [Fact]
        public void Subtraction_Returns_CorrectDifference()
        {
            ArithematicOperations operations = new ArithematicOperations();
            int result = operations.DifferenceOfTwoNumbers(2, 3);
            Assert.Equal(-1, result);
        }
        [Fact]
        public void Division_Returns_CorrectResult()
        {
            ArithematicOperations operations = new ArithematicOperations();
            double result = operations.DivisionOfTwoNumbers(2, 3);
            Assert.Equal(0, result);
        }
        [Fact]
        public void Product_Returns_CorrectProduct()
        {

            ArithematicOperations operations = new ArithematicOperations();
            double result = operations.ProductOfTwoNumbers(2, 3);
            Assert.Equal(6, result);
        }

    }
}