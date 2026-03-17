using System;
using System.Collections.Generic;
using System.Linq;
class Employee
{
    public int Id;
    public string Name;
    public string Department;
    public double BaseSalary;
    public virtual double CalculateSalary()
    {
        return BaseSalary;
    }
}
class FullTimeEmployee : Employee
{
    public double Bonus;
    public override double CalculateSalary()
    {
        return BaseSalary + Bonus;
    }
}
class ContractEmployee : Employee
{
    public int HoursWorked;
    public double HourlyRate;
    public override double CalculateSalary()
    {
        return HoursWorked * HourlyRate;
    }
}
class Program
{
    static List<Employee> list = new List<Employee>();
    static void Main()
    {
        int choice = 0;

        while (choice != 7)
        {
            Console.WriteLine("\n1.Add FullTime");
            Console.WriteLine("2.Add Contract");
            Console.WriteLine("3.View All");
            Console.WriteLine("4.Search by Dept");
            Console.WriteLine("5.Sort by Salary");
            Console.WriteLine("6.Delete");
            Console.WriteLine("7.Exit");
            Console.Write("Enter choice: ");
            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Wrong input");
                continue;
            }
            if (choice == 1)
            {
                AddFullTime();
            }
            else if (choice == 2)
            {
                AddContract();
            }
            else if (choice == 3)
            {
                View();
            }
            else if (choice == 4)
            {
                Search();
            }
            else if (choice == 5)
            {
                Sort();
            }
            else if (choice == 6)
            {
                Delete();
            }
        }
    }    static void AddFullTime()
    {
        FullTimeEmployee e = new FullTimeEmployee();

        Console.Write("Id: ");
        int.TryParse(Console.ReadLine(), out e.Id);

        Console.Write("Name: ");
        e.Name = Console.ReadLine();

        Console.Write("Dept: ");
        e.Department = Console.ReadLine();

        Console.Write("Salary: ");
        double.TryParse(Console.ReadLine(), out e.BaseSalary);

        Console.Write("Bonus: ");
        double.TryParse(Console.ReadLine(), out e.Bonus);

        list.Add(e);

        Console.WriteLine("Added FullTime");
    }

    static void AddContract()
    {
        ContractEmployee e = new ContractEmployee();

        Console.Write("Id: ");
        int.TryParse(Console.ReadLine(), out e.Id);

        Console.Write("Name: ");
        e.Name = Console.ReadLine();

        Console.Write("Dept: ");
        e.Department = Console.ReadLine();

        Console.Write("Hours: ");
        int.TryParse(Console.ReadLine(), out e.HoursWorked);

        Console.Write("Rate: ");
        double.TryParse(Console.ReadLine(), out e.HourlyRate);

        list.Add(e);

        Console.WriteLine("Added Contract");
    }
    static void View()
    {
        if (list.Count == 0)
        {
            Console.WriteLine("No data");
            return;
        }

        foreach (Employee e in list)
        {
            string type = "Contract";

            if (e is FullTimeEmployee)
            {
                type = "FullTime";
            }

            Console.WriteLine(e.Id + " " + e.Name + " " + e.Department + " " + type + " Salary:" + e.CalculateSalary());
        }
    }
    static void Search()
    {
        Console.Write("Enter dept: ");
        string d = Console.ReadLine();

        foreach (Employee e in list)
        {
            if (e.Department.ToLower() == d.ToLower())
            {
                Console.WriteLine(e.Name + " " + e.CalculateSalary());
            }
        }
    }
    static void Sort()
    {
        var sorted = list.OrderByDescending(x => x.CalculateSalary()).ToList();

        foreach (Employee e in sorted)
        {
            Console.WriteLine(e.Name + " " + e.CalculateSalary());
        }
    }
    static void Delete()
    {
        Console.Write("Enter Id: ");
        int id;
        int.TryParse(Console.ReadLine(), out id);
        Employee found = null;
        foreach (Employee e in list)
        {
            if (e.Id == id)
            {
                found = e;
                break;
            }
        }
        if (found == null)
        {
            Console.WriteLine("Not found");
        }
        else
        {
            list.Remove(found);
            Console.WriteLine("Deleted");
        }
    }
}