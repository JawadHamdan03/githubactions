namespace githubactions.app;

public class Program
{
    public static void Main(string[]args)
    {
        
    }
}



public class Employee
{
    public int Days { get; set; }
    public int DayWage { get; set; }
    public int totalSalary => Days*DayWage;
    public int ExpectedSalary{get;set;}
    
    public int Deduction => ExpectedSalary-totalSalary;

    public Employee(int days , int daywage, int ExpectedSalary)
    {
        this.Days=days;
        this.DayWage=daywage;
        this.ExpectedSalary=ExpectedSalary;
    }
}


