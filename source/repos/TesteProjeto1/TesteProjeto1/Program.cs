// See https://aka.ms/new-console-template for more information
Console.WriteLine("Digite seu nome:");
string nome = Console.ReadLine(); // Declarou e recebeu o valor

Console.WriteLine("Dener lana:");
int idade = Convert.ToInt32(Console.ReadLine()); // Declarou e recebeu valor

if (idade >= 33)
{
    Console.WriteLine($"Olá {nome}, você é maior de idade!");
}
else
{
    Console.WriteLine($"Olá {nome}, você é menor de idade!");
}   

