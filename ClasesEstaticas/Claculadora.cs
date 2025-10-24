namespace Operaciones
{
    public static class Calculadora
    {
        public static string Suma(int num1, int num2)

        {
            int resultado = num1 + num2;
            return ResultadoOperacion(resultado);
        }

        public static string Resta(int num1, int num2)

        {
            int resultado = num1 - num2;
            return ResultadoOperacion(resultado);
        }

        public static string Multiplicacion(int num1, int num2)

        {
            int resultado = num1 * num2;
            return ResultadoOperacion(resultado);
        }

        public static string Divicion(int num1, int num2)

        {
            int resultado = num1 / num2;
            return ResultadoOperacion(resultado);
        }

        public static string ResultadoOperacion(int resultado)
        {
            return $"El resultado de la operacion es {resultado}";
        }
}
}