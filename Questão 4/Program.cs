//Desenvolva um programa que receba a idade de uma pessoa e exiba a categoria dela com
//base na idade: "Criança" (0-12), "Adolescente" (13-17), "Adulto" (18-64) ou "Idoso" (65+).

int idade;

Console.Write("Informe a idade: ");
idade = int.Parse(Console.ReadLine());

if (idade <= 12)
{
    Console.WriteLine("A pessoa é uma Criança");
}
else if (idade > 12 && idade <= 17)
{
    Console.WriteLine("A pessoa é um Adolescente");
}
else if (idade > 17 && idade <= 64)
{
    Console.WriteLine("A pessoa é um Adulto");
}
else
{
    Console.WriteLine("A pessoa é um idoso");
}