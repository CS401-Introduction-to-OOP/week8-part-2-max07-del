namespace Variant2;
class Program
{
    public static void Main()
    {
        Point p1 = new Point {x=74, y=83};
        Point p2 = p1;
        p2.x =777;

        p1.Print();
        p2.Print();
        Console.WriteLine();

        PointRef a = new PointRef {x=0, y=0};
        PointRef b=a;

        b.x = 52;
        a.Print();
        b.Print();

        Console.WriteLine();
        BoxingTester.Test();
        Console.WriteLine("Відпрацьовано успішно.");
    }
    
}