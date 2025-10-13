using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Corte_2
{
    public class Vector
    {
        private const int TAMAÑO = 10;
        private int[] notas = new int[TAMAÑO];

        public int Posicion { get; set; }

        public bool Agregar(int nota)
        {
            if (Posicion < TAMAÑO)
            {
                notas[Posicion] = nota;
                Posicion++;
                return true;
            }
            return false;
        }

        public string show()
        {
            String datos = "";  

            for (int i = 0; i < Posicion; i++)
            {
                for (int j = i+1; j < Posicion; j++)
                {
                   if (notas[j] > notas[i])
                    {
                       int temp = notas[i];
                       notas[i] = notas[j];
                       notas[j] = temp;
                    }
                }
            }
            for (int i = 0; i < 3; i++)
            {
                datos = datos + notas[i] + "  |  ";
            }

            return datos;
        }

    }
}
