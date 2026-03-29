namespace Variant2;
public static class BoxingTester
{
    public static void Test()
    {
        int x = 777777;
        object z = x;
        int y = (int)z;
        Console.WriteLine($"x = {x}");
        Console.WriteLine($"z = {z}");
        Console.WriteLine($"y = {y}");
    }
}