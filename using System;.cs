using System;

// ================= ІНТЕРФЕЙСИ =================
public interface IAnimal
{
    void Golos();
    void Poroda();

    string Name { get; set; }
    int Age { get; set; }
}

// Ієрархія інтерфейсів
public interface IName
{
    string Name { get; set; }
}

public interface IAge
{
    int Age { get; set; }
}

public interface IGolos
{
    void Golos();
}

public interface IPoroda
{
    void Poroda();
}

// ================= БАЗОВИЙ КЛАС =================
public class Animal
{
    public string Type { get; set; }
}

// ================= КІШКА =================
public class Cat : Animal, IAnimal, IName, IAge, IGolos, IPoroda
{
    public string Name { get; set; }
    public int Age { get; set; }

    public void Golos()
    {
        Console.WriteLine($"Кішка {Name} каже: Мяу");
    }

    public void Poroda()
    {
        Console.WriteLine("Порода: Британська");
    }
}

// ================= СОБАКА =================
public class Dog : Animal, IAnimal, IName, IAge, IGolos, IPoroda
{
    public string Name { get; set; }
    public int Age { get; set; }

    public void Golos()
    {
        Console.WriteLine($"Собака {Name} каже: Гав");
    }

    public void Poroda()
    {
        Console.WriteLine("Порода: Вівчарка");
    }
}

// ================= БАНК =================
public interface IAccount
{
    void NewAccount();
    void DeleteAccount();
}

public class BankAccount : IAccount
{
    public double Balance { get; set; }

    public void NewAccount()
    {
        Console.WriteLine("Рахунок створено");
    }

    public void DeleteAccount()
    {
        Console.WriteLine("Рахунок видалено");
    }
}

// Поточний рахунок
public class CurrentAccount : BankAccount
{
    public void Deposit(double amount)
    {
        Balance += amount;
        Console.WriteLine($"Поповнення: {amount}, Баланс: {Balance}");
    }

    public void Withdraw(double amount)
    {
        if (Balance >= amount)
        {
            Balance -= amount;
            Console.WriteLine($"Знято: {amount}, Баланс: {Balance}");
        }
        else
        {
            Console.WriteLine("Недостатньо коштів");
        }
    }
}

// Депозитний рахунок
public class DepositAccount : BankAccount
{
    public void Deposit(double amount)
    {
        Balance += amount;
        Console.WriteLine($"Депозит поповнено: {amount}, Баланс: {Balance}");
    }

    public void Withdraw(double amount)
    {
        Console.WriteLine(" З депозиту не можна знімати кошти");
    }
}

// ================= MAIN =================
class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // --- Тварини ---
        Console.WriteLine("=== ТВАРИНИ ===");

        Cat cat = new Cat { Name = "Мурка", Age = 2 };
        Dog dog = new Dog { Name = "Рекс", Age = 4 };

        cat.Golos();
        cat.Poroda();

        dog.Golos();
        dog.Poroda();

        // --- Банк ---
        Console.WriteLine("\n=== БАНК ===");

        CurrentAccount acc1 = new CurrentAccount();
        acc1.NewAccount();
        acc1.Deposit(1000);
        acc1.Withdraw(300);

        DepositAccount acc2 = new DepositAccount();
        acc2.NewAccount();
        acc2.Deposit(5000);
        acc2.Withdraw(1000);
    }
}