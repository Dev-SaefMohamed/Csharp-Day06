using System;

// Problem 1: Struct with default & parameterized constructors + ToString
// Explanation: Demonstrates how to create a struct with fields, different constructors, and override ToString to display formatted output.
struct Point
{
    public int X;
    public int Y;

    public Point(int value) // Default: X=Y=value
    {
        X = value;
        Y = value;
    }

    public Point(int x, int y) // Parameterized
    {
        X = x;
        Y = y;
    }

    public override string ToString()
    {
        return $"({X}, {Y})";
    }
}

// Problem 2: Class with different access modifiers
// Explanation: Shows private, internal, and public members and their accessibility.
class TypeA
{
    private int F = 10;    // Only inside this class
    internal int G = 20;   // Inside same assembly
    public int H = 30;     // Accessible anywhere
}

// Problem 3: Struct with encapsulation
// Explanation: Uses private fields with getter/setter methods and a property.
struct Employee
{
    private int EmpId;
    private string Name;
    private double Salary;

    public string GetName() => Name;
    public void SetName(string name) => Name = name;

    public double EmployeeSalary
    {
        get { return Salary; }
        set { Salary = value; }
    }
}

// Problem 4: Constructor overloading in struct
// Explanation: Demonstrates multiple constructors to initialize struct differently.
struct Point2
{
    public int X;
    public int Y;

    public Point2(int x) // Only X specified
    {
        X = x;
        Y = 0;
    }

    public Point2(int x, int y) // Both specified
    {
        X = x;
        Y = y;
    }
}

// Problem 5: Custom ToString format
// Explanation: Overrides ToString to provide a descriptive string format.
struct Point3
{
    public int X;
    public int Y;

    public Point3(int x, int y)
    {
        X = x;
        Y = y;
    }

    public override string ToString()
    {
        return $"Point Coordinates -> X: {X}, Y: {Y}";
    }
}

// Problem 6: Value type vs Reference type
// Explanation: Shows difference between struct (value type) and class (reference type) behavior.
struct PointStruct
{
    public int X;
}

class EmployeeClass
{
    public int X;
}

class Program
{
    static void Main()
    {
        // Example for Problem 1
        Point p1 = new Point(5);
        Point p2 = new Point(2, 3);
        Console.WriteLine(p1);
        Console.WriteLine(p2);

        // Example for Problem 2
        TypeA obj = new TypeA();
        Console.WriteLine(obj.H);

        // Example for Problem 3
        Employee emp = new Employee();
        emp.SetName("John");
        emp.EmployeeSalary = 5000;
        Console.WriteLine($"{emp.GetName()} - Salary: {emp.EmployeeSalary}");

        // Example for Problem 4
        Point2 pt1 = new Point2(10);
        Point2 pt2 = new Point2(4, 7);
        Console.WriteLine($"Point2: {pt1.X}, {pt1.Y}");
        Console.WriteLine($"Point2: {pt2.X}, {pt2.Y}");

        // Example for Problem 5
        Point3 pt3 = new Point3(6, 8);
        Console.WriteLine(pt3);

        // Example for Problem 6
        PointStruct ps1 = new PointStruct { X = 5 };
        PointStruct ps2 = ps1;
        ps2.X = 10;
        Console.WriteLine($"Struct: {ps1.X}, {ps2.X}"); // Different values

        EmployeeClass ec1 = new EmployeeClass { X = 5 };
        EmployeeClass ec2 = ec1;
        ec2.X = 10;
        Console.WriteLine($"Class: {ec1.X}, {ec2.X}"); // Same value
    }
}
