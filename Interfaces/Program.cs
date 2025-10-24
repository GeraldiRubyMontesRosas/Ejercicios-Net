using System;
int num1 = 0;
int num2 = 0;
CalculatorService calculator = new CalculatorService();
Console.WriteLine("Escribe el primer numero:");
num1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Escribe el segundo numero:");
num2 = Convert.ToInt32(Console.ReadLine());


Console.WriteLine("Suma: " + calculator.Add(num1, num2));
Console.WriteLine("Resta: " + calculator.Subtract(num1, num2));
Console.WriteLine("Multiplicacion: " + calculator.Multiply(num1,num2));
Console.WriteLine("Division: " + calculator.Divide(num1, num2));