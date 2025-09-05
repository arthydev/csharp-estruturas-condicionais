//1. Escreva um programa que leia um número inteiro do usuário e verifique se ele é positivo,
//negativo ou zero. Exiba uma mensagem apropriada para cada caso.

int numero;
Console.Write("Digite um número inteiro: ");
numero = int.Parse(Console.ReadLine());

if (numero == 0)
{
    Console.WriteLine("\nO número digitado é zero");
}
else if (numero > 0)
{
    Console.WriteLine("O número digitado é Positivo");
}
else
{
    Console.WriteLine("O número digitado é Negativo");
};