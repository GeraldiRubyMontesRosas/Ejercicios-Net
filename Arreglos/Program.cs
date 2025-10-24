char nombre1 = "Ruby";
char nombre2 = "Felipe";

//string[4] nombres; //Este es un arreglo
//nombres = new string[4]; esta es una instancia de un arreglo

char[] nombres = new char[4];

nombres[0] = "Melissa";
nombres[1] = "Dulce";
nombres[2] = "Rogelio";
nombres[3] = "Fabian";

Console.WriteLine("Los nombres son: ");
foreach (char nombre in nombres)
{
    Console.WriteLine(nombre);
}

List<char> nombres2 = new List<char>();
nombres2.Add("Melissa");
nombres2.Add("Dulce");
nombres2.Add("Rogelio");
nombres2.Add("Fabian");

foreach (char nombre in nombres2)
{
    Console.WriteLine(nombre);
}