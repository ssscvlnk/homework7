namespace homework7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            //Book book1 = new Book("Война и мир", "Толстой", 1869, true);
            //Book book2 = new Book();
            //book1.PrintInfo();
            //book2.PrintInfo();
            //2
            //BankAccount account = new BankAccount();
            //account.Deposit(1000);
            //account.Withdraw(500);
            //account.PrintBalance();
            //3
            //Car car = new Car("Tesla Model S", 200);
            //car.Accelerate(120);
            //Console.WriteLine($"Модель: {car.model}, Текущая скорость: {car.speed} км/ч");
            //car.Brake();
            //Console.WriteLine($"После торможения: {car.speed} км/ч");
            //4
            //Dice dice6 = new Dice();
            //Dice dice12 = new Dice(12);
            //Console.Write("6-гранный кубик: ");
            //Console.WriteLine($"{dice6.Roll()}, {dice6.Roll()}, {dice6.Roll()}");
            //Console.Write("12-гранный кубик: ");
            //Console.WriteLine($"{dice12.Roll()}, {dice12.Roll()}, {dice12.Roll()}");
            //5
            Character voin = new Character(200, 60);
            Character mag = new Character(120, 85);
            Character luchnik = new Character(150, 65);
            voin.Attack();
        }
    }
}
