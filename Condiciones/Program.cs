int edad = 0;
Console.WriteLine("Escribe tu edad: ");
edad = Convert.ToInt32(Console.ReadLine()); // si el valor es nulo lo converte en 0 
//edad = int.Parse(Console.ReadLine()); si el valor es nulo falla pero es mejor para buscar errores 
if (edad >= 18)// operador logico no se necesitan las llaves ya que la ejecucion en la aplicacion es directa si se requieren añadir lineas de funcionalidad si se necesitan las llaves {}
    Console.Write("Eres mayor de edad");
    //Console.Write("Eres mayor de edad"); es necesario poner { } para que se pueda poner mas de un writeline  si no sale error 
else
    Console.Write("Eres menor de edad");
