List<string> listaNombres = new List <string>();
List <string> listaApellidos = new List<string>();

listaNombres.Add("Ruby");
listaNombres.Add("Fabian");
listaNombres.Add("Liz");
listaNombres.Add("Maria");
listaNombres.Add("Melissa");

listaApellidos.Add("Montes");
listaApellidos.Add("Palma");
listaApellidos.Add("Rosas");
listaApellidos.Add("Almora");
listaApellidos.Add("Perez");

foreach(string nombre in listaNombres)
{
    foreach (string apellido in listaApellidos)
    {
        Console.WriteLine($"{nombre} {apellido}");
    }
}