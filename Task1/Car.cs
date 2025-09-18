using System;

class Car
{
    public string Mark { get; set; }
    public int Year { get; set; }
    public int Probeg { get; set; }

    public Car(string mark, int year, int probeg)
    {
        Mark = mark;
        Year = year;
        Probeg = probeg;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Марка: {Mark}, Год: {Year}, Пробег: {Probeg}");
    }

    public bool IsOld()
    {
        int currentYear = DateTime.Now.Year;
        return (currentYear - Year) > 10;
    }
}
