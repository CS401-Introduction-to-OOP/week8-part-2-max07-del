namespace Variant3;

public class DataItem
{
    public string Id;
    public byte[] Payload;

    public long GetSize() => Payload.Length;
}