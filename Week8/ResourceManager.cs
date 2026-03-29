namespace Variant1;

public class ResourceManager<T> where T : Resource
{
    private List<T> items=new();
    public void Add(T i)
    {
        items.Add(i);
        }
    public void OpenAll()
    {
        foreach (T i in items)
        {
            i.Open();
            }
    }
    public void CloseAll()
    {
        foreach (T i in items)
        {
            i.Close();
            }
    }
}