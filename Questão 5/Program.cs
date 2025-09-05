//Crie um programa que simule uma calculadora simples. O usuário deve fornecer dois
//números e uma operação (adição, subtração, multiplicação, divisão). O programa deve
//executar a operação correspondente e exibir o resultado.

int n1, n2, op;
char sinal;

Console.Write("Informe o primeiro número: ");
n1 = int.Parse(Console.ReadLine());
Console.Write("Informe a operação (+, -, * ou /): ");
sinal = char.Parse(Console.ReadLine());
Console.Write("Informe o segundo número: ");
n2 = int.Parse(Console.ReadLine());

switch (sinal)
{
    case '+':
        op = n1 + n2;
        Console.WriteLine("O resultado da operação é: {0}", op);
        break;
    case '-':
        op = n1 - n2;
        Console.WriteLine("O resultado da operação é: {0}", op);
        break;
    case '*':
        op = n1 * n2;
        Console.WriteLine("O resultado da operação é: {0}", op);
        break;
    case '/':
        op = n1 / n2;
        Console.WriteLine("O resultado da operação é: {0}", op);
        break;
}