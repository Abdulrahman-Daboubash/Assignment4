
using assignment6.Abstract;
using assignment6.Helper;

namespace assignment6.Classes
{
    public class CurrentAccount : BankAccountBase
    {
        public CurrentAccount(int balance) : base(balance)
        {
        }

        public override void Withdraw(decimal amount)
        {
            
            if (!BankHelper.ValidateAmount(amount) && amount > (Balance + 500) )
            {
                throw new Exception("Invalid Balance");
            }
            else
            {
                
                Balance -= amount;
            }
        }
    }
}
