namespace MockLibrary
{
    public class Calculator
    {
        private IUSD_INR_ExchangeRateFeed _feed;
        public Calculator(IUSD_INR_ExchangeRateFeed feed)
        {
            _feed = feed;
        }
        public int ConvertUSDToINR(int units)
        {
            return units * _feed.GetActualUSDValue();
        }
    }
}
