using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pryPracticaEvaluaion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //7.- Crear una funcion que permita calcular y retornar el total que se pagara por todos los trabajadores

            //Arreglo
            string[,] Nomina =
            {
                //         0                 1    2    3    4    5    6     7   8   9   10  11  12
                //     Empleados             L    M    m    J    V   Pa.D   As  Fa  Pago Des Gra PagoFinal     
                { "Juan Pérez López",       "1", "1", "1", "1", "1", "50",  "", "", "", "", "", "" },
                { "María García Hernández", "1", "0", "1", "1", "1", "60",  "", "", "", "", "", "" },
                { "Carlos Sánchez Ruiz",    "1", "1", "0", "0", "1", "50",  "", "", "", "", "", "" },
                { "Ana Martínez Torres",    "1", "1", "1", "1", "0", "80",  "", "", "", "", "", "" },
                { "Luis Rodríguez Cruz",    "1", "1", "1", "1", "1", "150", "", "", "", "", "", "" },
                { "Sofía López Vargas",     "1", "1", "1", "1", "1", "100", "", "", "", "", "", "" },
                { "Jorge Ramírez Flores",   "1", "0", "1", "1", "0", "80",  "", "", "", "", "", "" },
                { "Daniela Gómez Castillo", "1", "0", "0", "0", "1", "100", "", "", "", "", "", "" }
            };

            //Procedimineto - Dias de asistencia
            ContadorAsistencias(Nomina);

            //Procedimiento - Pago
            CalcularPago(Nomina);

            //Imprmir tabla
            ImprimirTabla(Nomina);

            //Funcion - Pago por todos los trabajadores
            Console.WriteLine("\nEl total a pagar (sin gratificacion): $" + CalcularTotal(Nomina));

        }//Fin main


        //Imprimir tabla
        static void ImprimirTabla(string[,] Nomina)
        {
            int[] ancho = {30, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10};

            Console.WriteLine("{0, -30}{1, -10}{2, -10}{3, -10}{4, -10}{5, -10}{6, -10}{7, -10}{8, -10}{9, -10}{10, -10}{11, -10}{12, -10}", "-Empleados-", "Lun", "Mar", "Mie", "Jue", "Vie", "-PagoDia-", "-Asis-", "-Faltas-", "-Pago-", "-Descuento-", "-Grati-", "-PagoFinal-");
            for (int f = 0; f < Nomina.GetLength(0); f++)
            {
                for (int c = 0; c < Nomina.GetLength(1); c++)
                {
                    Console.Write(Nomina[f, c].PadRight(ancho[c]));
                }
                Console.WriteLine();
            }
        }

        //Procedimineto - Dias de asistencia
        static void ContadorAsistencias(string[,] Nomina)
        {
            for (int f = 0; f < Nomina.GetLength(0); f++)
            {
                //Varibale de contador
                int conAsistencias = 0;

                for (int c = 0; c < Nomina.GetLength(1) - 7; c++)
                {
                    if (Nomina[f, c] == "1")
                    {
                        conAsistencias++;
                    }
                }

                //Almacenar en tabla
                Nomina[f, 7] = conAsistencias.ToString();
            }
        }

        //Procedimiento - Pago
        static void CalcularPago(string[,] Nomnia)
        {
            for (int f = 0; f < Nomnia.GetLength(0); f++)
            {
                //Variables
                float pagoTrabajador = 0;

                pagoTrabajador = float.Parse(Nomnia[f, 6]) * float.Parse(Nomnia[f, 7]);

                //Almacenar Pago en tabla
                Nomnia[f, 9] = pagoTrabajador.ToString();
            }
        }

        //Funcion - Pago por todos los trabajadores
        static float CalcularTotal(string[,] Nomina)
        {
            //Variable contador
            float contPagos = 0;

            for (int f = 0; f < Nomina.GetLength(0); f++)
            {
                contPagos = contPagos + float.Parse(Nomina[f, 9]);
            }

            return contPagos;
        }

    }
}