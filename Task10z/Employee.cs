using System;

namespace Task10z;

class Employee
{
    public string Name { get; set; }
    public double Salary { get; set; }
    public Employee(string name, double salary)
    {
        Name = name;
        Salary = salary;
    }
    public void IncreaseSalary(double percent)
    {
        if (percent<0)
        {
            Console.WriteLine("должен быть быть поюсовым.");
            return;
        }
        Salary+=Salary*percent/100;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Имя: {Name}, Зарплата: {Salary}");
    }
}