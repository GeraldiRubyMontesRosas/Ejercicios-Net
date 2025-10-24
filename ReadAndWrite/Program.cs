string nombre = "";
int edad = 0;
string fecha = ""; //Aqui se declara la variable

Console.WriteLine("Escribe tu nombre: ");
nombre = Console.ReadLine(); // usuario escribe el valor de la variable nombre

bool edadValida = false;
while (!edadValida)
{
    Console.WriteLine("Escribe tu edad (número): ");
    string entradaEdad = Console.ReadLine();

    if (int.TryParse(entradaEdad, out edad))
    {
        edadValida = true; // ✅ Edad convertida con éxito
    }
    else
    {
        Console.WriteLine("Por favor escribe un número válido para la edad.");
    }
}

Console.WriteLine("Escribe la fecha de hoy: ");
fecha = Console.ReadLine();

Console.WriteLine("Hola " + nombre + ", ¿Como estas?, " + "tu edad es: " + edad + ", la fecha de hoy es: " + fecha);

