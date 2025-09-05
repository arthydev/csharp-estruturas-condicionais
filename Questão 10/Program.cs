//10. Construa um algoritmo que calcule o peso ideal de uma pessoa. Dados de entrada: altura e
//sexo. Fórmulas para cálculo do peso:
//peso ideal de homem = (72,7 x altura) - 58
//peso ideal da mulher = (62,1 x altura) - 44,7

double altura, pesoIdeal;
string sexo;

Console.Write("Informe sua altura: ");
altura = double.Parse(Console.ReadLine());
Console.Write("Informe seu sexo: ");
sexo = Console.ReadLine();

if (sexo == "masculino" || sexo == "Masculino")
{
    pesoIdeal = (72.7 * altura) - 58;
    Console.WriteLine("Seu peso ideal é {0}", pesoIdeal);
}
else if (sexo == "feminino" || sexo == "Feminino")
{
    pesoIdeal = (62.1 * altura) - 44.7;
    Console.WriteLine("Seu peso ideal é {0}", pesoIdeal);
}
