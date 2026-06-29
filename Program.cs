//Declare Enum for EmployeeType

enum EmployeeType
{
    Manager=101,
    Developer,
    Designer
}
//Struct for Employee
struct Employee
{
    public int Id; //Field
    public string Name;
}

interface IPayment
{
    public void Pay();
}
//Abstract class Person
abstract class Person
{
    public abstract void Work();
}
//Derive Class
class Developer: Person, IPayment
{
    public void Pay()
    {
        Console.WriteLine("Salary Paid Rs 50k");
    }
    public override void Work()
    {
        Console.WriteLine("Developer is writing code");
    }
}
//sealed class
public sealed class Company
{
    public void show()
    {
        Console.WriteLine("This is sealed class");
    }
}

class Program
{
    public static void Main()
    {
        Employee employee;

        employee.Id = 101;
        employee.Name = "Babita";

        Console.WriteLine($"Employee Id is {employee.Id} and Name is {employee.Name}");

        //Enum
        EmployeeType employeeType = EmployeeType.Developer;
        Console.WriteLine("Emplouee Type:" + employeeType);

        //Abstract + Interface
        Developer dev = new Developer();
        dev.Work();
        dev.Pay();

        //Sealed Class
        Company company = new Company();
        company.show();

        Console.WriteLine("Program has been terminated");
    }
}