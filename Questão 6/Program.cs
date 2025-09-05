//6. Desenvolva um programa que leia o nome e as três notas de um aluno. Calcule a média das
//notas e exiba se o aluno foi aprovado (média ≥ 7), em recuperação (5 ≤ média < 7) ou
//reprovado (média < 5).

double nota1, nota2, nota3, media;

Console.Write("Informe a primeira nota: ");
nota1 = double.Parse(Console.ReadLine());
Console.Write("Informe a segunda nota: ");
nota2 = double.Parse(Console.ReadLine());
Console.Write("Informe a terceira nota: ");
nota3 = double.Parse(Console.ReadLine());

media = (nota1 + nota2 + nota3) / 3;

if (media >= 7)
{
    Console.WriteLine("O aluno foi Aprovado!");
}
else if (media >= 5 && media < 7)
{
    Console.WriteLine("O aluno está de recuperação!");
}
else
{
    Console.WriteLine("O aluno foi Reprovado!");
}