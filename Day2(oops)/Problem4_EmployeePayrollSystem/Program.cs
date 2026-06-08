using System;
using System.Collections.Generic;

// Abstract Base Class
abstract class Employee
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; }

    // Encapsulation
    protected double Salary;

    public Employee(int employeeId, string employeeName)
    {
        EmployeeId = employeeId;
        EmployeeName = employeeName;
    }

    // Abstraction
    public abstract void CalculateSalary();

    public void DisplayInfo(string type)
    {
        Console.WriteLine($"Employee: {EmployeeName}");
        Console.WriteLine($"Type: {type}");
        Console.WriteLine($"Salary: {Salary}");
        Console.WriteLine();
    }
}

// Permanent Employee
class PermanentEmployee : Employee
{
    private double BasicSalary;
    private double Bonus;

    public PermanentEmployee(int employeeId, string employeeName,
                             double basicSalary, double bonus)
        : base(employeeId, employeeName)
    {
        BasicSalary = basicSalary;
        Bonus = bonus;
    }

    public override void CalculateSalary()
    {
        Salary = BasicSalary + Bonus;
    }
}

// Contract Employee
class ContractEmployee : Employee
{
    private int HoursWorked;
    private double RatePerHour;

    public ContractEmployee(int employeeId, string employeeName,
                            int hoursWorked, double ratePerHour)
        : base(employeeId, employeeName)
    {
        HoursWorked = hoursWorked;
        RatePerHour = ratePerHour;
    }

    public override void CalculateSalary()
    {
        Salary = HoursWorked * RatePerHour;
    }
}

class Program
{
    static void Main()
    {
        List<Employee> employees = new List<Employee>()
        {
            new PermanentEmployee(101, "Nandini", 80000, 4000),
            new ContractEmployee(102, "Bhaggi", 1300, 200)
        };

        foreach (Employee emp in employees)
        {
            emp.CalculateSalary();

            if (emp is PermanentEmployee)
            {
                emp.DisplayInfo("Permanent");
            }
            else if (emp is ContractEmployee)
            {
                emp.DisplayInfo("Contract");
            }
        }
    }
}
