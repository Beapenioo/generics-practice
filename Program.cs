class Box<T>
{
    public T? Item { get; private set; }

    public void SetAndPrintItem(T item)
    {
        Item = item;
        Console.WriteLine(Item);
    }


}

class Watcher<T>
{
    public event Action<T>? OnValueChanged;

    private T? value;

    public void SetValue(T newValue)
    {
        value = newValue;
        OnValueChanged?.Invoke(value);
    }

}

class Program
{
    public static void Main()
    {
        /* Box<int> boxInt = new Box<int>();
         Box<string> boxString = new Box<string>();

         boxInt.SetAndPrintItem(5);
         boxString.SetAndPrintItem("Ali");


         Box<int> boxInt2 = new Box<int>();
         boxInt2.SetAndPrintItem(10);


         int xBuyuk = Buyuk(boxInt.Item, boxInt2.Item);
         Console.WriteLine(xBuyuk);

         */


        Watcher<int> sayiWatcher = new Watcher<int>();
        sayiWatcher.OnValueChanged += (deger) => Console.WriteLine($"Yeni değer: {deger}");
        sayiWatcher.SetValue(42);

        Watcher<int> sayiWatcher2 = new Watcher<int>();
        sayiWatcher2.OnValueChanged += (deger) => Console.WriteLine($"Yeni değer: {deger}");
        sayiWatcher2.SetValue(45);



        Watcher<string> stringWatcher = new Watcher<string>();
        stringWatcher.OnValueChanged += (metin) => Console.WriteLine($"Metin: {metin}");
        stringWatcher.SetValue("merhaba");

    }


    static T Buyuk<T>(T a, T b) where T : IComparable<T>
    {
        if (a.CompareTo(b) > 0) return a;
        else return b;
    }

}


