using Week5WORKSHOP;

public class Teacher
{
    public string Name;

    public void Teaching()
    {
        Console.WriteLine("Teacher teaches English");
    }

    sealed public int SalaryInfo()
    {
        Console.WriteLine("Salary Cannot be overridden");
    }
    
        
    

}