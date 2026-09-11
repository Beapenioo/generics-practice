class Box<T>
{
    public T? Item {get; private set;}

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


        Box<int> boxInt2 = new Box<int>();
        boxInt2.SetAndPrintItem(10);


        int xBuyuk = Buyuk(boxInt.Item, boxInt2.Item);
        Console.WriteLine(xBuyuk);
    }


    static T Buyuk<T>(T a, T b) where T : IComparable<T>
    {
        if (a.CompareTo(b) > 0) return a;
        else return b;
    }

}

