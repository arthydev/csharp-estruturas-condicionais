//Desenvolva um programa que peça ao usuário para entrar com um número de 1 a 7 e exiba
//o dia da semana correspondente (1 para domingo, 2 para segunda-feira, etc.). Caso o número
//não esteja nesse intervalo, exiba "Número inválido".

int numero;

Console.Write("Informe um número de 1 a 7: ");
numero = int.Parse(Console.ReadLine());

switch (numero)
{
    case 1:
        Console.WriteLine("O dia da semana é Domingo");
        break;
    case 2:
        Console.WriteLine("O dia da semana é Segunda-Feira");
        break;
    case 3:
        Console.WriteLine("O dia da semana é Terça-Feira");
        break;
    case 4:
        Console.WriteLine("O dia da semana é Quarta-Feira");
        break;
    case 5:
        Console.WriteLine("O dia da semana é Quinta-Feira");
        break;
    case 6:
        Console.WriteLine("O dia da semana é Sexta-Feira");
        break;
    case 7:
        Console.WriteLine("O dia da semana é Sábado");
        break;
    default: 
        Console.WriteLine("Número invalido");
        break;
}