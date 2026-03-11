
using assignment6.Helper;

namespace assignment6.Abstract
{
    public abstract class BankAccountBase
    {
        public string AccountNumber { get; set; } = BankHelper.GenerateAccountNumber();
        private decimal _Balance { get; set; }
        public decimal Balance
        {
            set
            {
                if (!BankHelper.ValidateAmount(value+500))
                { 
                    throw new Exception("Invalid Balance");
                }
                else
                {
                    _Balance = value;
                }
            }
            get
            {
                return _Balance;
            }

        }
        public BankAccountBase(int balance)
        {
            
            Balance = balance;
            
        }

        public virtual void Deposit (decimal amount)
        {
            if (!BankHelper.ValidateAmount(amount))
            {
                throw new Exception("Invalid Balance");
            }else
            {
                _Balance += amount;
            }
        }
        public abstract void Withdraw(decimal amount);
        public void Print()
        {
            Console.WriteLine($"Account Number : {AccountNumber}");
            Console.WriteLine($"Balance : {_Balance}");
        }

    }
}