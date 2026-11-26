Console.Write("Insira a sua idade: ");

if (!int.TryParse(Console.ReadLine(), out int idade))
{
    Console.WriteLine("Idade inválida: Insira uma idade entre 0 e 120.");
    return;
}

if (idade < 0 || idade > 120)
{
    Console.WriteLine("Idade fora do intervalo: Insira uma idade entre 0 e 120.");
    return;
}

if (idade >= 18)
    Console.WriteLine("Maior de idade.");
else
    Console.WriteLine("Menor de idade.");

