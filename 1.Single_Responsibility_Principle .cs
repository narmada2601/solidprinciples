using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace solidprinciples
{
    public class Employee
    {
        public string Name { get; set; }
        public int HoursWorked { get; set; }

        public decimal HourlyRate { get; set; } 
    
        public decimal CalculateSalary()
        {
            return HoursWorked * HourlyRate;
        }
        public void SaveToFile()
        {
            File.WriteAllText("employee.txt",$"Nmae:{Name },Hours worked:{HoursWorked}");

        }
//        Problem: Employee class does two jobs: calculate salary and file persistence, violating SRP.
    }
}

