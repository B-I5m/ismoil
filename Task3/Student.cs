using System;
class Student
{
    public string Name { get; set; }
    public int Age { get; set;}
    public Student(string name)
    {
        Name = name;
        Age = 18;
    }
    public Student(string name, int age)
    {
        Name = name;
        Age = age;
    }
    public bool IsAdult()
    {
        return Age >= 18;
    }
}