//Iniciação do programa
Console.WriteLine("Olá, seja muito bem vindo a calculadora de médias de tempo da STEM Racing!");
Console.WriteLine("Quatro corridas serão contabilizadas");
// Menu de opções
Console.WriteLine("Menu: \na - Média com tempo de reação(tempo do piloto) \nb - Média sem tempo de reação(tempo do piloto)");
Console.WriteLine("\n");
string escolha = Console.ReadLine()!.ToLower();
double tempo1 = 0, tempo2 = 0, tempo3 = 0, tempo4 = 0;
Console.WriteLine("-----------------------------------------------------------------");
if (escolha == "a")
{
    Console.WriteLine("Tempo do carro 1:");
    double tempoCarro = double.Parse(Console.ReadLine()!);
    Console.WriteLine("Tempo de reação 1:");
    double tempoReacao = double.Parse(Console.ReadLine()!);
    tempo1 = tempoCarro + tempoReacao;

    Console.WriteLine("\n");

    Console.WriteLine("Tempo do carro 2:");
    tempoCarro = double.Parse(Console.ReadLine()!);
    Console.WriteLine("Tempo de reação 2:");
    tempoReacao = double.Parse(Console.ReadLine()!);
    tempo2 = tempoCarro + tempoReacao;

    Console.WriteLine("\n");

    Console.WriteLine("Tempo do carro 3:");
    tempoCarro = double.Parse(Console.ReadLine()!);
    Console.WriteLine("Tempo de reação 3:");
    tempoReacao = double.Parse(Console.ReadLine()!);
    tempo3 = tempoCarro + tempoReacao;

    Console.WriteLine("\n");

    Console.WriteLine("Tempo do carro 4:");
    tempoCarro = double.Parse(Console.ReadLine()!);
    Console.WriteLine("Tempo de reação 4:");
    tempoReacao = double.Parse(Console.ReadLine()!);
    tempo4 = tempoCarro + tempoReacao;
}
else if (escolha == "b")
{
    Console.WriteLine("Tempo do carro 1:");
    tempo1 = double.Parse(Console.ReadLine()!);

    Console.WriteLine("\n");

    Console.WriteLine("Tempo do carro 2:");
    tempo2 = double.Parse(Console.ReadLine()!);

    Console.WriteLine("\n");

    Console.WriteLine("Tempo do carro 3:");
    tempo3 = double.Parse(Console.ReadLine()!);

    Console.WriteLine("\n");

    Console.WriteLine("Tempo do carro 4:");
    tempo4 = double.Parse(Console.ReadLine()!);
}
else
{
    Console.WriteLine("Opção inválida. Por favor, reinicie o programa e escolha 'a' ou 'b'.");
}
Console.WriteLine("\n");
Console.WriteLine($"Considerando os tempos: {tempo1}, {tempo2}, {tempo3}, {tempo4}");
decimal media = (decimal)((tempo1 + tempo2 + tempo3 + tempo4) / 4);
Console.WriteLine(escolha == "a"
    ? $"A média dos tempos do carro com tempo de reação é: {media}"
    : $"A média dos tempos do carro sem tempo de reação é: {media}");