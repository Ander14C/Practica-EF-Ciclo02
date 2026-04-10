using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilioteca_1;

namespace Practica_char_EF
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Class1 AJCA = new Class1();
            AJCA.Generar_alumnos(); 
            AJCA.notasT1();         
            Console.Clear();      
            AJCA.notasT2();  
            Console.Clear(); 
            AJCA.notasT3();   
            Console.Clear();
            AJCA.notasEF();  
            Console.Clear();
            AJCA.registro(); 
            Console.ReadKey();
        }
    }
}
