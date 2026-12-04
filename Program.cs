//Sesion 25: Introduccion a la recursividad 
using System;
namespace CS8
{
    class Program
    {
        //Funcion principal
        static void Main(string[] args)
        {
            //Inicializacion
            int producto = 1;
            int i = 4;
            while ( i >= 1)
            {
            producto *= i;
             i -= 1;

}

//Recursividad: Cualidad de recursivo.
//Recursivo: algo que se contiene a si mismo un numero indefinido de veces

//Sintaxis de una funcion recursiva
/*
    tipo_dato_devuelto identificador_funcion(parametros)
    {
        if (condicion_base)
        {
            return valor_base;
        }
        else
        {
            return identificador_funcion(parametros_modificados);
        }
    }
*/

//Ejemplo 1 : Funcion recursiva
int factorial (int n)
{
    if (n == 0)
    {
        return 1;
    }
    else
    {
        return n * factorial(n - 1);
    }
}
        }
    }
}

//sesion 27: Invocaciones, devoluciones y evaluaciones de funciones
int a = 8, b = 9;
int FuncionS(int a, int b)
{
    if (a == 0 && b == 0)
    {
        return 0;
    }
    else
    {
        if (a > 0)
        {
            return a + FuncionS(a - 1, b);
        
        }
        else
        {
            return b + FuncionS(a, b - 1);
        }
    }
}
Console.WriteLine("Devolucion de la funcion S: " + FuncionS(a, b));

{
    {
        {
            // Clase 27
            // Jaime Castan 331-06
            int numero = 8;
            
            int ContarDivisores(int valor, int divisor)
            {
              
                if (divisor == 1) 
                {
                    return 1;
                }
                else
                {
                    if (valor % divisor == 0)
                    {
                        return 1 + ContarDivisores(valor, divisor - 1);
                    }
                    else
                    {
                        return 0 + ContarDivisores(valor, divisor - 1);
                    }
                }
            }
            Console.WriteLine($"Resultado: {ContarDivisores(numero, numero)}");
        }
    }
} 