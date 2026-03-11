

using assignment6.Abstract;
using assignment6.Helper;

namespace assignment6.Classes
{
    public class SavingAccount : BankAccountBase
    {
        public SavingAccount(int balance) : base(balance)
        {
        }

        public override void Withdraw(decimal amount) 
        {
            if (!BankHelper.ValidateAmount(amount) && amount > Balance)
            {
                throw new Exception("Invalid Balance");
            } else
            {
                Balance -= amount;
            }
        }
    }
}
