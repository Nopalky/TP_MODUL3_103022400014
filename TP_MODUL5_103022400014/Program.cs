class HaloGeneric
{
    public static void Sapauser<Type>(Type X)
    {
        Console.WriteLine("Halo User: " + X);
    }
}

class DataGeneric<Type>
{
    private Type data;
    public DataGeneric(Type data)
    {
        this.data = data;
    }
    public void PrintData()
    {
        Type Y = this.data;
        Console.WriteLine("Data yang tersimpan adalah: " + Y);
    }
}

public class main
{
    public static void Main(string[] args)
    {
        HaloGeneric.Sapauser<string>("Nopal");
        DataGeneric<int> dataInt = new DataGeneric<int>(2);
        dataInt.PrintData();
    }
}

    