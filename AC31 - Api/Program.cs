using System;
using System.Net.Http;
using System.Threading;
class Program
{
    static void Main()
    {
        HttpClient client = new HttpClient(); // esto sirve para conectar el objeeto a internet

        string valorAnterior = ""; // esto guarda el último valor de la última vez que se ha llamado a la API

        while (true) // bucle permanente
        {
            string nuevoValor = client.GetStringAsync("https://api.alternative.me/v1/ticker/bitcoin/?convert=EUR").Result; // guarda el JSON en una variable llamada nuevoValor, utilizamos una API del precio del Bitcoin y sus distintos valores, ya que es una api en cambio constante

            if (nuevoValor != valorAnterior) // comprueba si el valor nuevo  y el antiguo valor son iguales
            {
                Console.WriteLine("Ha habido un nuevo cambio: " + nuevoValor); // le dice al ususario que hay un nuevo valor en la API y le dice cual es este nuevo valor
                valorAnterior = nuevoValor; //iguala nuevo valor a valor anterior para que cuando se repita el programa se guarde este valor para la siguiente consulta
            }
            else // si el valor anterior y el nuevo es el mismo, el programa indica al usuario que no ha habido cambios
            {
                Console.WriteLine ("No ha habido cambios");
            }
            Thread.Sleep(10000); // comprueba cada 10 segundos (10.000 milisegundos) si hay una nueva petición
        }
    }
}