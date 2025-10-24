
using Operaciones;
Operaciones.Calculadora calculadora = new Operaciones.Calculadora();
int num1 = 0;
int num2 = 0;
Console.WriteLine("Escribe el num1:");
num1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Escribe el num2:");
num2 = Convert.ToInt32(Console.ReadLine());

int num =0;
Console.WriteLine("Escribe un numero del 1 al 4:");
num = Convert.ToInt32(Console.ReadLine());

switch (num)
{
    case 1:
    int resultadoSuma = calculadora.Suma(num1, num2);
    Console.WriteLine($"La suma de {num1} y {num2} es: {resultadoSuma}");
    break; 

    case 2:
    int resultadoResta = calculadora.Resta(num1, num2);
    Console.WriteLine($"La resta de {num1} y {num2} es: {resultadoResta}");
    break;

    case 3:
    int resultadoMultiplicacion = calculadora.Multiplicacion( num1, num2);
    Console.WriteLine($"La multiplicacion de {num1} y {num2}: { resultadoMultiplicacion}");
    break;

    case 4:
    int resultadoDivicion = calculadora.Divicion(num1,num2);
    Console.WriteLine($"La divicion de {num1} y {num2}: {resultadoDivicion}");
    break;

    default:
    Console.WriteLine("No se encontro el numero");
    break;

}