namespace Variant2;
public class PointRef
{
    public int x {get;set;}
    public int y {get;set;}

    public void Print()
    {
        Console.WriteLine($"Координати: x={x}, y={y}");
    }
}