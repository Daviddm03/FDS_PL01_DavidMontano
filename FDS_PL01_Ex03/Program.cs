// Configuração da cultura para pt PT: Vírgula como separador decimal.
using System.Globalization;
CultureInfo culture = new CultureInfo("pt-PT");

// 1. Ler e validar o preço (0 a 500 EUR, inclusive).
Console.Write("Preço unitário (ex: 12,50): ");
if (!decimal.TryParse(Console.ReadLine(), out decimal preco))
{
    Console.WriteLine("Preço inválido: Escreve um número, por exemplo 12,50.");
    return;
}

if (preco < 0 || preco > 500)
{
    Console.WriteLine("Preço fora do intervalo: Usa 0 a 500 EUR.");
    return;
}

//2. Ler e validar a quantidade (1 a 20 unidades, inclusive).
Console.Write("Quantidade: ");
if (!int.TryParse(Console.ReadLine(), out int quantidade))
{
    Console.WriteLine("Quantidade inválida: Escreve um número inteiro.");
    return;
}

if (quantidade < 1 || quantidade > 20)
{
    Console.WriteLine("Quantidade fora do intervalo: Usa 1 a 20 unidades.");
    return;
}

// 3. Calcular o preço total.
decimal subTotal = preco * quantidade;
decimal desconto;

if (subTotal >= 100)
    desconto = subTotal * 0.10m;
else
    desconto = 0m;

decimal total = subTotal - desconto;
Console.WriteLine("O valor total é: {0}€ unidade: {1} Desconto: {2}€", total, quantidade, desconto);
