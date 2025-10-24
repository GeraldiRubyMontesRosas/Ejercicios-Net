int Suma(int num1 = 0, int num2 = 0)

{
    Console.WriteLine("Escribe un numero: ");
    num1 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Escribe el segundo numero");
    num2 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine($"La suma de {num1} + {num2} es: {num1 + num2}");
    int resultado = num1 + num2;
    return num1 + num2;
}
int numeroResultado = Suma(5, 10);
Console.WriteLine($"El resultado de la suma es: {numeroResultado}");

//Suma(5 + 10);
 



