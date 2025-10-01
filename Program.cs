namespace Morozova_ISP_231_Lab7_ClassWork;

class Program
{
    static void Main(string[] args)
    {
        // Student student = new Student();
        // Student student2 = new();
        // student2.name = "Olesya";
        // student2.age = 18;
        // student2.group = "ISP-231";
        // student2.PrintInfo();
        // Console.WriteLine($"{student2.name} совершеннолетняя - {student2.IsAdult()}");

        // Car car = new();
        // car.model = "Nissan";
        // car.Accelerate(80);

        // Player player = new();
        // player.TakeDamage(45);
        // Console.WriteLine(player.GetHealth());

        // TV television = new TV();
        // television.SetVolume(78);
        // television.SetVolume(100);

        // Student student1 = new Student();
        // Student student2 = new Student("Olesya");
        // Student student3 = new Student("Olesya", 17);
        // Student student4 = new Student("Olesya", 17, "ISP-231");
        // student1.PrintInfo();
        // student2.PrintInfo();
        // student3.PrintInfo();
        // student4.PrintInfo();
        
        // Person.Print();

        // Bank account = new Bank();
        // account.Deposit(50);
        // account.Withdraw(23);

        // Person bob = new(65);
        // bob.CheckAge();
        // Person tom = new Person(23);
        // tom.CheckAge();
        // Console.WriteLine(Person.retirementAge);
        // Person.retirementAge = 67;

        Console.WriteLine("Введите количество карт на выбор: ");
        string? line = Console.ReadLine();
        if (int.TryParse(line, out int numberOfCards))
        {
            foreach (string card in CardPicker.PickSomeCards(numberOfCards))
            {
                Console.WriteLine(card);
            }
        }
        else
        {
            Console.WriteLine("Введите корректрое число.");
        }
    }

    // class Person()
    // {
    //     static public void Print()
    //     {
    //         Console.WriteLine("He");
    //     }
    // }
}

