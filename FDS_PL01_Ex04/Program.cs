Console.Write("Selecione a opção: \n1 - Computador\n2 - Portátil\n3 - Impressora\nOpção: ");

if (!int.TryParse(Console.ReadLine(), out int opcao))
{
    Console.WriteLine("Opção inválida.");
    return;
}

switch (opcao)
{
    case 1:
        Console.WriteLine("1 -> Computador");
        break;
    case 2:
        Console.WriteLine("2 -> Portátil");
        break;
    case 3:
        Console.WriteLine("3 -> Impressora");
        break;
    default:
        Console.WriteLine("Opção inválida.");
        break;
}