/*
    Simple DepartmentBudget, transfer between departments and manage balances using and improving my basics of OOP.
*/
using System.Text;

class DepartmentBudget
{
    // Criar o nome do departamento
    public string Name { get; set; }
    public int AnnualLimit { get; set; }
    private double _balance;

    public double Balance // Saldo
    {
        get => _balance;
        set
        {
            if (value < 0 || value > AnnualLimit) throw new ArgumentOutOfRangeException(nameof(value),
                $"Limite anual alcançado \"{AnnualLimit}€\" ou Saldo encontra-se negativo.");

            _balance = value;
        }
    }
    // Criar um construtor porque o nome do departamento é obrigatório e o limite annual vem com um valor padrão.
    public DepartmentBudget(string name, int annualLimit = 10000)
    {
        Name = name;
        AnnualLimit = annualLimit;
    }

    // Criar um método para fazer transferências.
    public double TransferTo(DepartmentBudget sender, DepartmentBudget destination, double amount)
    {
        // Preciso de saber para que departamento estou a transaferir o dinheiro e depois sim fazer o cálculo.
        // Sender e Destination ajuda-me no main, preciso de fazer o cálculo agora.
        sender.Balance = sender.Balance - amount;
        destination.Balance = destination.Balance + amount;
        return sender.Balance;
    }
}

class Program
{
    static void Main() // criar os departamentos como arrays.
    {
        Console.OutputEncoding = Encoding.UTF8;

        double transferedAmount = 0;
        int option;

        // Criar 2 departamentos,
        DepartmentBudget marketingDepartment = new DepartmentBudget("Marketing", annualLimit: 25000);
        DepartmentBudget engineeringDepartment = new DepartmentBudget("Engineering");

        // Colocar o saldo válido em um e noutro não para ver o que dá.
        marketingDepartment.Balance = 24723;
        engineeringDepartment.Balance = 10000;

        try
        {
            engineeringDepartment.Balance = 10000;
            marketingDepartment.Balance = 24723;
        }
        catch (ArgumentOutOfRangeException arg)
        {
            Console.WriteLine($"Ocorreu um erro: {arg.Message}");
        }

        do
        {
            Console.WriteLine("Para quem deseja efetuar uma transferência?");
            Console.WriteLine("\n1 - Transferir para Marketing");
            Console.WriteLine("2 - Transferir para Engineering");
            Console.WriteLine("3 - Consultar Saldo de Marketing");
            Console.WriteLine("4 - Consultar Saldo de Engineering");
            Console.WriteLine("0 - Sair");
            Console.Write("\nOpção: ");
            option = int.Parse(Console.ReadLine()!);

            // Criar uma simulação de transferência de dinheiro do marketing para engineering, vice-versa.
            switch (option)
            {
                case 1:
                    Console.WriteLine($"\nQual o valor da transferência?");
                    transferedAmount = double.Parse(Console.ReadLine()!);
                    engineeringDepartment.TransferTo(engineeringDepartment, marketingDepartment, transferedAmount);
                    break;
                case 2:
                    Console.WriteLine($"\nQual o valor da transferência?");
                    transferedAmount = double.Parse(Console.ReadLine()!);
                    marketingDepartment.TransferTo(marketingDepartment, engineeringDepartment, transferedAmount);
                    break;
                case 3:
                    Console.WriteLine($"Saldo do {marketingDepartment.Name}: {marketingDepartment.Balance}");
                    break;
                case 4:
                    Console.WriteLine($"Saldo do {engineeringDepartment.Name}: {engineeringDepartment.Balance}");
                    break;
                case 0:
                    Console.WriteLine("A sair...");
                    Environment.Exit(0);
                    break;

                default:
                    Console.WriteLine("Insira apenas as opções existentes.");
                    break;
            }
        } while (option != 0);
    }
}

