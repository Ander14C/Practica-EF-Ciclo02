using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Bilioteca_1
{
    public class Class1
    {
        string[] dic_nombres = new string[] { "Juan", "Ana", "Luis", "María", "Carlos", "Elena", "Pedro", "Sofía", "Mateo", "Lucía"};
        string[] dic_apellidos = new string[] { "García", "Pérez", "López", "Sánchez", "Torres", "Ramírez", "Flores", "Rojas", "Castro", "Mendoza"};
        string[] alumnos = new string[10];
        // Matriz que almacena las notas de los alumnos. Tiene 10 filas (alumnos) y 4 columnas (T1, T2, T3, EF)
        int[,] matriz_notas = new int[10, 4];
        int[,] notas = new int [10,5];

        public void Generar_alumnos()
        {
            Random r = new Random();
            for (int i = 0; i < alumnos.Length; i++) //Se repite el bucle para que llene el arreglo de 10 alumnos que se pide en el string
            {
                int i_nombre = r.Next(0, dic_nombres.Length);//Numero aleatorio para que eliga el nombre 
                int i_ape1 = r.Next(0, dic_apellidos.Length);//Numero aleatorio para que eliga el primer apellido
                int i_ape2 = r.Next(0, dic_apellidos.Length);//Numero aleatorio para que eliga el segundo apellido
                //la varibale "dic_nombres[i_nombre]" la variable dic_nombre es la lista de los nombres y el [i_nombre] es el numero aleatorio que lo escoge
                alumnos[i] = dic_nombres[i_nombre] + " " + dic_apellidos[i_ape1] + " " + dic_apellidos[i_ape2];
            }
        }
        public void notasT1()
        {
            int col = 0; // Columna 0 de la matriz corresponde a las notas del T1 (primer trimestre)
            Random r = new Random(); // Crea un objeto Random para generar números aleatorios
            Console.WriteLine("--------Ingresar notas T1--------"); // Muestra un título para indicar qué notas se están generando
            Console.WriteLine();
            for (int i = 0; i < matriz_notas.GetLength(0); i++) // Recorre todas las filas de la matriz (cada alumno)
            {
                int nota = r.Next(0, 21); // Genera una nota aleatoria entre 0 y 20
                Console.WriteLine(alumnos[i] + ": " + nota); // Muestra el nombre del alumno junto con su nota generada
                matriz_notas[i, col] = nota; // Guarda la nota en la matriz en la fila del alumno y columna del trimestre (T1)
                Thread.Sleep(500); // Pausa la ejecución por 500 milisegundos para que la salida se vea pausada
            }
        }
        public void notasT2()
        {
            int col = 1; // Columna correspondiente al Trimestre 2
            Random r = new Random(); 
            Console.WriteLine("--------Ingresar notas T2--------");
            Console.WriteLine();
            for (int i = 0; i < matriz_notas.GetLength(0); i++) 
            {
                int nota = r.Next(0, 21); 
                Console.WriteLine(alumnos[i] + ": " + nota); 
                matriz_notas[i, col] = nota; 
                Thread.Sleep(500);
            }
        }
        public void notasT3()
        {
            int col = 2; // Columna correspondiente al Trimestre 3
            Random r = new Random(); 
            Console.WriteLine("--------Ingresar notas T3--------");
            Console.WriteLine();
            for (int i = 0; i < matriz_notas.GetLength(0); i++)
            {
                int nota = r.Next(0, 21);
                Console.WriteLine(alumnos[i] + ": " + nota); 
                matriz_notas[i, col] = nota; 
                Thread.Sleep(500); 
            }
        }
        public void notasEF()
        {
            int col = 3; // Columna correspondiente al Examen Final (EF)
            Random r = new Random();
            Console.WriteLine("--------Ingresar notas EF--------");
            Console.WriteLine();
            for (int i = 0; i < matriz_notas.GetLength(0); i++)
            {
                int nota = r.Next(0, 21);
                Console.WriteLine(alumnos[i] + ": " + nota);
                matriz_notas[i, col] = nota;
                Thread.Sleep(500);
            }
        }
        public void registro ()
        {
            Console.WriteLine("Nombre y Apellido\t\tT1\tT2\tT3\tEF");
            Console.WriteLine();
            for (int i = 0; i < matriz_notas.GetLength(0); i++) // Recorre cada fila (alumno)
            {
                if (alumnos[i].Length <= 24) // Ajusta el espaciado si el nombre es corto
                {
                    Console.Write(alumnos[i] + "\t\t");
                }
                else
                {
                    Console.Write(alumnos[i] + "\t");
                }
                for (int j = 0; j < matriz_notas.GetLength(1); j++) // Recorre cada columna (nota)
                {
                    Console.Write(matriz_notas[i, j] + "\t");
                }
                Console.WriteLine(); // Salto de línea después de cada alumno
            }
        }
    }
}
