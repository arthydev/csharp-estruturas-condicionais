//2. Crie um programa que leia três números inteiros e determine qual é o maior e qual é o menor.
//Exiba os resultados.

int n1, n2, n3;

Console.Write("Informe o primeiro número: ");
n1 = int.Parse(Console.ReadLine());
Console.Write("Informe o segundo número: ");
n2 = int.Parse(Console.ReadLine());
Console.Write("Informe o terceiro número: ");
n3 = int.Parse(Console.ReadLine());

if (n1 > n2 && n1 > n3)
{
    Console.WriteLine("O número {0} é o maior", n1);
}
else if (n1 < n2 && n1 < n3)
{
    Console.WriteLine("O número {0} é o menor", n1);
}

if (n2 > n1 && n2 > n3)
{
    Console.WriteLine("O número {0} é o maior", n2);
}
else if (n2 < n1 && n2 < n3)
{
    Console.WriteLine("O número {0} é o menor", n2);
}

if (n3 > n2 && n3 > n1)
{
    Console.WriteLine("O número {0} é o maior", n3);
}
else if (n3 < n2 && n3 < n1)
{
    Console.WriteLine("O número {0} é o menor", n3);
}