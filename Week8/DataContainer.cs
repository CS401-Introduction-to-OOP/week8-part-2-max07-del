namespace Variant3;

public class DataContainer<T> where T : DataItem
{
    private List<T> k = new();
    public void AddItem(T ks)
    {
        k.Add(ks);
        }
    public long GetTotalSize()
    {
        long total = 0;
        foreach (T ks in k)
        {
            total += ks.GetSize();
            }
        return total;
    }
}