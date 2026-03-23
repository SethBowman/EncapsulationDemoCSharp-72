namespace EncapsulationDemoCSharp_72;

class Program
{
    static void Main(string[] args)
    {
        var john = new Person();
        john.Name = "John";
        john.Age = 42;

        var currentWalletAmount = john.CheckFunds();
        Console.WriteLine($"Current wallet amount: ${currentWalletAmount}");
        
        john.AddFunds(55.76);
        
        currentWalletAmount = john.CheckFunds();
        Console.WriteLine($"Current wallet amount: ${currentWalletAmount}");
        
        john.RemoveFunds(22.64);
        
        currentWalletAmount = john.CheckFunds();
        Console.WriteLine($"Current wallet amount: ${currentWalletAmount}");
    }
}