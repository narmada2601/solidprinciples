using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public class Employees
{
    public string Name { get; set; }
    public virtual void PerformResponsibility()
    {
        Console.WriteLine($"{Name} is performing general employee responsibilities.");
    }
}
public class Manager : Employees
{
    public override void PerformResponsibility()
    {
        Console.WriteLine($"{Name} is managing a team.");
    }
}
public class Developer : Employees
{
    public override void PerformResponsibility()
    {
        Console.WriteLine($"{Name} is coding.");
    }
}
public class LSPusage
{
    public static void Main()
    {
        Employees employee = new Manager() { Name = "Manisha" };
        employee.PerformResponsibility();

        employee = new Developer() { Name = "Narmada" };
        employee.PerformResponsibility();
    }
}
