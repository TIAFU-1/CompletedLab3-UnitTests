using MyRootLib;
using Xunit;

namespace MyRootLibTest
{
    public class UnitTest1
    {
        [Fact]
        public void TestMyPowCustom()
        {
            // Arrange
            double baseNum = 2;
            double exp = 3;
            double third = 2;
            double expected = 64; 

            // Act
            double actual = Root.MyPow(baseNum, exp, third);

            // Assert
            Assert.Equal(expected, actual);
        }
    }
}