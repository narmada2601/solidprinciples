using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Bird
{
    public virtual void Fly()
    {
        Console.WriteLine("Flying");
    }
}

public class Sparrow : Bird
{
    public override void Fly()
    {
        Console.WriteLine("Sparrow flying");
    }
}

public class Ostrich : Bird
{
    public override void Fly()
    {
        throw new NotSupportedException("Ostriches can't fly.");
    }
}

public class Program
{
    public static void Main()
    {
        Bird sparrow = new Sparrow();
        sparrow.Fly();  // Works well

        Bird ostrich = new Ostrich();
        ostrich.Fly();  // Throws exception - violates LSP
    }
}
