//Escreva um programa que receba a temperatura em graus Celsius e a converta para
//Fahrenheit. Se a temperatura estiver abaixo de 0°C, exiba uma mensagem informando que
//está "Muito frio"; se estiver entre 0°C e 30°C, informe "Clima agradável"; e se for maior
//que 30°C, informe "Muito quente".

double tempF, tempC;

Console.WriteLine("Informe a temperatura em Fahrenheit");
tempF = double.Parse(Console.ReadLine());
tempC = (tempF - 32) / 1.8;

if (tempC < 0)
{
    Console.WriteLine("Está muito frio");
}
else if (tempC > 0 && tempC <= 30)
{
    Console.WriteLine("Clima agradável");
}
else
{
    Console.WriteLine("Está muito quente");
}