using Variant3;
class Program
{
    public static void Main()
    {
        DataContainer<DataItem> data = new DataContainer<DataItem>();
        int count = 10000;
        for (int i = 0; i < count; i++)
                                        {
                                            data.AddItem(new DataItem
                                            {
                                                Id = "data-" + i,
                                                Payload = new byte[1024]
                                            });
                                        }

        Console.WriteLine(data.GetTotalSize());
        GC.Collect();
        Console.WriteLine(data.GetTotalSize());

        Console.WriteLine("Відпрацьовано успішно.");
    }
    
}