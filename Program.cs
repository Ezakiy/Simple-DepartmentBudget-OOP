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
    public double TransferTo(DepartmentBudget destination, double amount)
    {
        // Throw Arguments, validations.
        // -- Se a quantidade for <= 0 então avisamos ao utilizador que ele tem que enviar um valor acima de zero
        if(amount <= 0) throw new InvalidOperationException
                ("\nQuantidade tem de ser maior que zero.");

        // Verificar se temos _balance suficiente para enviar aquele amount.
        if (amount > Balance) throw new InvalidOperationException
                ($"\nNão possui dinheiro suficiente para enviar {amount}€. Saldo total {Name}: {_balance}€");

        Balance = Balance - amount;
        destination.Balance = destination.Balance + amount;

        return Balance;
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
        DepartmentBudget engineeringDepartment = new DepartmentBudget("Engineering", annualLimit: 25000);

        try
        {
            marketingDepartment.Balance = 5000;
            engineeringDepartment.Balance = 10000;  
        }
        catch (ArgumentOutOfRangeException arg)
        {
            Console.WriteLine($"Ocorreu um erro: {arg.Message}");
        }

        do
        {
            Console.WriteLine("\nPara quem deseja efetuar uma transferência?");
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
                case 1: // Fazer um try catch neste case
                    Console.WriteLine($"\nQual o valor da transferência?");
                    transferedAmount = double.Parse(Console.ReadLine()!);

                    try
                    {
                        engineeringDepartment.TransferTo(marketingDepartment, transferedAmount);
                        Console.WriteLine("Transferência concluída.");
                    }
                    catch (InvalidOperationException arg)
                    {
                        Console.WriteLine(arg.Message);
                    }
                    Console.WriteLine("\nCarrega numa tecla para continuar...");
                    Console.ReadKey(true);
                    Console.Clear();
                    break;

                case 2: // Fazer um try catch neste case
                    Console.WriteLine($"\nQual o valor da transferência?");
                    transferedAmount = double.Parse(Console.ReadLine()!);

                    try
                    {
                        marketingDepartment.TransferTo(engineeringDepartment, transferedAmount);
                        Console.WriteLine("Transferência concluída.");
                    }
                    catch (InvalidOperationException arg)
                    {
                        Console.WriteLine(arg.Message);
                    }
                    Console.WriteLine("\nCarrega numa tecla para continuar...");
                    Console.ReadKey(true);
                    Console.Clear();
                    break;

                case 3:
                    Console.WriteLine($"Saldo do {marketingDepartment.Name}: {marketingDepartment.Balance}");
                    Console.WriteLine("\nCarrega numa tecla para continuar...");
                    Console.ReadKey(true);
                    Console.Clear();
                    break;

                case 4:
                    Console.WriteLine($"Saldo do {engineeringDepartment.Name}: {engineeringDepartment.Balance}");
                    Console.WriteLine("\nCarrega numa tecla para continuar...");
                    Console.ReadKey(true);
                    Console.Clear();
                    break;

                case 0:
                    Console.WriteLine("A sair...");
                    Environment.Exit(0);
                    break;

                default:
                    Console.WriteLine("Insira apenas as opções existentes.");
                    Console.WriteLine("\nCarrega numa tecla para continuar...");
                    Console.ReadKey(true);
                    Console.Clear();
                    break;
            }

        } while (option != 0);
    }
}

