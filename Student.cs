
class Student
{
    public string name;
    public int age;
    public string group;

    public Student()
    {
        Console.WriteLine("Создание студента");
        name = "Неизвестно";
        age = 18;
        group = "Неизвествено";
    }
    
    public Student(string yourName)
    {
        name = yourName;
        age = 18;
        group = "Неизвествено";
    }
    
    public Student(string name, int age)
    {
        this.name = name;
        this.age = age;
        group = "Неизвествено";
    }
    
    public Student(string yourName, int yourAge, string yourGroup)
    {
        name = yourName;
        age = yourAge;
        group = yourGroup;
    }
    
    public void PrintInfo()
    {
        Console.WriteLine($"Имя - {name}, " +
                          $"возраст - {age}, " +
                          $"группа - {group}");
    }

    public bool IsAdult()
    {
        return age >= 18;
    }
}