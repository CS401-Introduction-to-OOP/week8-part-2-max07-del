namespace Variant1;

public class NetworkResource : Resource, IDisposable
{
    public NetworkResource(string name) : base(name)
    {
        }
    public override void Open()
    {
        IsOpen = true;
        Console.WriteLine($"Відкрито: {Name}");
    }
    public override void Close()
    {
        IsOpen = false;
        Console.WriteLine($"Закрито: {Name}");
    }
    public void Dispose()
    {
        Close();
    }
}