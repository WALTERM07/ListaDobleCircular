using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Cancion
    {
        public string Nombre;
        public int Anio;
        public string Artista;
        public string Album;

        public Cancion(string nombre, int anio, string artista, string album)

        {
            Nombre = nombre;
            Anio = anio;
            Artista = artista;
            Album = album;


        }
        public override string ToString()
        {
            return $"Cancion : {Nombre} || Año:  {Anio} || Artista : {Artista} || Album : {Album}";
        }
    }
}
