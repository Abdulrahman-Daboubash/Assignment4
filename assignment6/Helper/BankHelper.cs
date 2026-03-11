

namespace assignment6.Helper
{
    public static class BankHelper
    {
        public const string BankName = "Mini Bank";
        public static string GenerateAccountNumber()
        {
            Random num = new Random();
            string _num = (num.Next(1000000, 10000000)).ToString();
            return _num;
        }
        public static bool ValidateAmount(decimal amount)
        {
            if (amount < 0)
            {
                return false;
            }
            return true;
        }
    }
}
