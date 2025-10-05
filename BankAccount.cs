
internal class BankAccount
{
    public string accountNumber = "123456789";
    private decimal balance = 0;
    public void Deposit(decimal amount)
    {
        this.balance += amount;
    }
    public void Withdraw(decimal amount)
    {
        if (amount > this.balance)
        {
            Console.WriteLine("Недостаточно средств на счёте!");
        }
        else
        {
            this.balance -= amount;
        }
    }
    public void PrintBalance()
    {
        Console.WriteLine($"Текущий баланс: {this.balance}");
    }
}

