Console.WriteLine("Escolha o serviço: \n1 - Diagnóstico \n2 - Configuração \n3 - Instalação \nOpção: ");
if (!int.TryParse(Console.ReadLine(), out int opcao))
{
    Console.WriteLine("Opção inválida. Por favor, insira um número válido.");
    return;
}

switch (opcao)
{
    
}