using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstructuraDatos_Practica_sem04
{
    public  class Program
    {
        static void Main(string[] args)
        {

            ListaCircularo lista = new ListaCircularo();
            Cancion c = new Cancion("Mil noches", 2022, " aribag ", "Para ti con desprecio");
            Cancion a = new Cancion("Soy Guapo ", 2022, " FaraonLoveShady", "RAAA");
            Cancion b = new Cancion("Upn", 2022, "aribag", "Para ti con desprecio");
            Cancion f = new Cancion("DTMF", 2025, "Bad Bunny ", "DTMF");


            lista.IngresarFinal(c);
            lista.IngresarFinal(a);
            lista.IngresarFinal(b);
            lista.IngresarInicio(f);

            lista.Mostrar();

            Console.WriteLine("------------------");
            lista.BuscarArtista("Bad Bunny");


        }
    }
}
