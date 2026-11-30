using System.Globalization;
CultureInfo culture = new CultureInfo("pt-PT");

Console.WriteLine("Escolha o serviço: \n1 -> Diagnóstico \n2 -> Configuração \n3 -> Instalação ");
Console.Write("Opção: ");
if (!int.TryParse(Console.ReadLine(), out int opcao))
{
    Console.WriteLine("Opção inválida. Por favor, insira um número válido.");
    return;
}

string servico;
decimal precoBase;

switch (opcao)
{
    case 1:
        servico = "Diagnóstico";
        precoBase = 18.00m;
        break;
    case 2:
        servico = "Configuração";
        precoBase = 25.00m;
        break;
    case 3:
        servico = "Instalação";
        precoBase = 40.00m;
        break;
    default:
        Console.WriteLine("Opção inválida.");
        return;
}

Console.Write("Estudante (S/N)? > ");
decimal precoBaseDesconto = 0m;
string estudante = Console.ReadLine() ?? "";
if (estudante == "S")
     precoBaseDesconto = precoBase * 0.10m;
else if (estudante != "N")
{
    Console.WriteLine("Você deve responder com (S/N)");
    return;
}
Console.Write("Urgente (S/N)? > ");
decimal suplemento = 0;
string urgencia = Console.ReadLine() ?? "";
if (urgencia == "S")
    suplemento = 12m;
else if (urgencia != "N")
{
    Console.WriteLine("Você deve responder com (S/N)!");
    return;
}
decimal total = precoBase - precoBaseDesconto + suplemento;
Console.WriteLine($"Serviço: {servico} EUR\nPreço Base: {precoBase:0.00} EUR\nDesconto: {precoBaseDesconto:0.00} EUR\nUrgência: {suplemento:0.00} EUR\nTotal: {total:0.00} EUR");


