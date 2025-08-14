using TestingCalculator;

namespace TestProject1
{
    [TestClass]
    public sealed class TestCalculator
    {
        [TestMethod]
        public void AddWhenCalledReturnSumOfArgument()
        {
            //Arrange
            var calculatorObj = new Calculator();
            //Act(Invoke)
            var result = calculatorObj.Add(2, 3);
            //Assert
            Assert.AreEqual(5, result);
           
        }

        [TestMethod]
        public void Add_WhenCalled_ReturnSumOfArgument()
        {
            //Arrange
            var calculatorObj = new Calculator();
            //Act(Invoke)
            var result = calculatorObj.Add(2, 3);
            //Assert
            Assert.AreEqual(6, result);

        }
        [TestMethod]
        public void Add_WhenCall_ReturnSumOfArgument()
        {
            //Arrange
            var calculatorObj = new Calculator();
            //Act(Invoke)
            var result = calculatorObj.Add(3, 3);
            //Assert
            Assert.AreEqual(6, result);

        }


    }
}
