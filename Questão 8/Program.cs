//Crie um programa que leia a quantidade de horas trabalhadas e o valor do salário por hora
//de um funcionário. Calcule o salário bruto e, considerando as faixas de desconto (8% até R$
//900,00; 9% de R$ 900,01 a R$ 1500,00; 10% de R$ 1500,01 a R$ 2500,00; 11% acima de
//R$ 2500,00), exiba o salário líquido do funcionário

double horas, salarioHora, salarioBruto, salarioLiquido;

Console.Write("Informe a quantidade de horas trabalhadas: ");
horas = double.Parse(Console.ReadLine());
Console.Write("Informe o valor da hora trabalhada: ");
salarioHora = double.Parse(Console.ReadLine());

salarioBruto = salarioHora * horas;

if (salarioBruto <= 900.00)
{
    salarioLiquido = salarioBruto - (salarioBruto * 0.08);
    Console.WriteLine("O salário liquido do funcionário será: {0:C}", salarioLiquido);
}
else if (salarioBruto > 900.00 && salarioBruto <= 1500.00)
{
    salarioLiquido = salarioBruto - (salarioBruto * 0.09);
    Console.WriteLine("O salário liquido do funcionário será: {0:C}", salarioLiquido);
}
else if (salarioBruto > 1500.00 && salarioBruto <= 2500.00)
{
    salarioLiquido = salarioBruto - (salarioBruto * 0.10);
    Console.WriteLine("O salário liquido do funcionário será: {0:C}", salarioLiquido);
}
else
{
    salarioLiquido = salarioBruto - (salarioBruto * 0.11);
    Console.WriteLine("O salário liquido do funcionário será: {0:C}", salarioLiquido); 
}
