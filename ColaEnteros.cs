using System;
using System.Collections.Generic;

namespace _2._8
{
    internal class ColaEnteros
    {
        public class ColaLlenaException : Exception
        {
            public ColaLlenaException() : base("La cola está llena.") { }
        }

        public class ColaVaciaException : Exception
        {
            public ColaVaciaException() : base("La cola está vacía.") { }
        }

        private int[] elementos;
        private int frente, final, max;
        private int cantidad;

        public ColaEnteros(int tamaño)
        {
            elementos = new int[tamaño];
            frente = 0;
            final = -1;
            max = tamaño;
            cantidad = 0;
        }

        public void Insertar(int valor)
        {
            if (cantidad == max)
                throw new ColaLlenaException();

            final = (final + 1) % max; // se mueve circularmente
            elementos[final] = valor;
            cantidad++;
        }

        public int Eliminar()
        {
            if (cantidad == 0)
                throw new ColaVaciaException();

            int eliminado = elementos[frente];
            frente = (frente + 1) % max; 
            cantidad--;
            return eliminado;
        }

        public List<int> ObtenerElementos()
        {
            List<int> lista = new List<int>();

            for (int i = 0; i < cantidad; i++)
            {
                int index = (frente + i) % max;
                lista.Add(elementos[index]);
            }

            return lista;
        }
    }
}
