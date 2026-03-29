namespace Variant2;
public struct Point
{
    public int x {get;set;}
    public int y {get;set;}

    public void Print()
    {
        Console.WriteLine($"Координати: x={x}, y={y}");
        }
}