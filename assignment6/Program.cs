using assignment6.Abstract;
using assignment6.Classes;

BankAccountBase save = new SavingAccount(200);
save.Deposit(300);
save.Withdraw(1);
save.Print();

Console.WriteLine("----------------------------------------");

BankAccountBase current = new CurrentAccount(200);
current.Deposit(300);
current.Withdraw(1000);
current.Print();