class Box<T>
{
    private T? Item;

    public void SetAndPrintItem(T item)
    {
        Item = item;
        Console.WriteLine(Item);
    }
}

class Program
{
    public static void Main()
    {
        Box<int> boxInt = new Box<int>();
        Box<string> boxString = new Box<string>();

        boxInt.SetAndPrintItem(5);
        boxString.SetAndPrintItem("Ali");
    }
}