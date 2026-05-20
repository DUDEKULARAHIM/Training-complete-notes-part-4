using MockLibrary;
using Moq;

namespace TestProject1
{
    public class UnitTest1
    {
        private IUSD_INR_ExchangeRateFeed GetMockERFeed()
        {
            Mock<IUSD_INR_ExchangeRateFeed> mockObj = new Mock<IUSD_INR_ExchangeRateFeed>();
            mockObj.Setup(m => m.GetActualUSDValue()).Returns(92);
            return mockObj.Object;
        }

        [Fact]
        public void Test1()
        {
            IUSD_INR_ExchangeRateFeed feed = this.GetMockERFeed();
            Calculator calculator = new Calculator(feed);
            int expected = 184;
            int actual = calculator.ConvertUSDToINR(2);
            Assert.Equal(expected, actual);
        }
    }
}
