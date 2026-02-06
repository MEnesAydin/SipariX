class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World!");
    }

    public void CreateAdmin()
    {
        Console.Write("Admin hesap adı girin: ");
        string admin = Console.ReadLine();
        Console.Write("Admin sifre girin: ");
        string password = Console.ReadLine();
    }
}