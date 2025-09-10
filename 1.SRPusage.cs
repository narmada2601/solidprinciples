using System;
using System.IO;
 public class Employee
{
    public string Name { get; set; }
    public int HoursWorked { get; set; }
    public decimal HourlyRate { get; set; }
}
public class SalaryCalculator
{
    public decimal CalculateSalary(Employee employee)
    {
        return employee.HoursWorked * employee.HourlyRate;
    }
}
public class EmployeeFileSaver
{
    public void SaveToFile(Employee employee)
    {
        File.WriteAllText("employee.txt", $"Name: {employee.Name}, Hours Worked: {employee.HoursWorked}, Hourly Rate: {employee.HourlyRate}");
    }
}
public class SRPusage
{
    public static void Main()
    {
        Employee emp = new Employee();
        Console.Write("enter employee Name");
        emp.Name = Console.ReadLine();

        Console.Write("Enter Hours Worked ");
        emp.HoursWorked = int.Parse(Console.ReadLine());

        Console.Write("Enter hourly rate: ");
        emp.HourlyRate = decimal.Parse(Console.ReadLine());

        SalaryCalculator calculator = new SalaryCalculator();
        decimal salary = calculator.CalculateSalary(emp);
        Console.WriteLine($"Calculated Salary: {salary}");

        EmployeeFileSaver save = new EmployeeFileSaver();
        save.SaveToFile(emp);
        save.SaveToFile(emp);

        Console.WriteLine("Employee details saved to employee.txt");

    }

}

