List<string> nombres2 = new List<string>();
nombres2.Add("Ruby");
nombres2.Add("Melissa");
nombres2.Add("Fabian");
nombres2.Add("Dulce");

int num = 0;
Console.WriteLine("Escribe un numero del 1 al 5:");
num = Convert.ToInt32(Console.ReadLine());

switch (nombres2[num])
{
    case "Ruby":
        Console.WriteLine("El nombre es Ruby");
        break;
    case "Melissa":
        Console.WriteLine("El nombre es Melissa");
        break;
    case "Fabian":
        Console.WriteLine("El nombre es Fabian");
        break;
    case "Dulce":
        Console.WriteLine("El nombre es Dulce");
        break;
    default:
        Console.WriteLine("No se encontro el nombre");
        break;
}