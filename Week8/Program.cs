namespace Variant1;
class Program
{
    public static void Main()
    {
        FileResource f = new FileResource("data.txt");
        NetworkResource n = new NetworkResource("week8.net");
        ResourceManager<Resource> dot = new ResourceManager<Resource>();
        
        dot.Add(f);
        dot.Add(n);
        dot.OpenAll();
        using (FileResource week8 = new FileResource("week8_maksym_pasko.txt"))
        {
            week8.Open();
            }
        dot.CloseAll();
        Console.WriteLine("Відпрацьовано успішно."); 
    }

}