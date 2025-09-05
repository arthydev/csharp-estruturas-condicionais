//Escreva um programa que leia um ano e verifique se ele é bissexto. Um ano é bissexto se for
//divisível por 4, mas não por 100, exceto se for divisível por 400.

int ano;
Console.WriteLine("Digite um ano:");
ano = int.Parse(Console.ReadLine());
if (ano % 4 == 0 && ano % 100 != 0)
{
    Console.WriteLine("O ano é bissexto");
}
else if (ano % 400 == 0)
{
    Console.WriteLine("O ano é bissexto");
}
else
{
    Console.WriteLine("O ano não é bissexto");
}