namespace pryupurtunidad
{
    //crear una funcion que permita calcular y retornar el total de litros restantes de la semana de todas las banbas
    internal class Program
    {
        static void Main(string[] args)
        {
            string[,] tablaGasolinera =
             {
             { "Bomba 1", "Premium", "27.6", "10000", "150", "200", "100", "350", "500", "100", "600", "", "", "" },
             { "Bomba 2", "Magna", "23.5", "15000", "200", "250", "150", "500", "400", "150", "500", "", "", "" },
             { "Bomba 3", "Premium", "27.6", "20000", "150", "100", "0", "450", "450", "350", "700", "", "", "" },
             { "Bomba 4", "Magna", "23.5", "15000", "300", "0", "300", "400", "0", "400", "800", "", "", "" },
             { "Bomba 5", "Premium", "27.6", "15000", "100", "300", "250", "350", "600", "100", "500", "", "", "" },
             { "Bomba 6", "Magna", "23.5", "10000", "150", "0", "500", "300", "500", "250", "600", "", "", "" }
             };

            mostrartabla(tablaGasolinera);
        }
        static void mostrartabla(string[,] tablaGasolinera)
        {
            for(int f=0;f<tablaGasolinera.GetLength(0);f++)
            {
                for (int c=0;c<tablaGasolinera.GetLength(0);c++)
                {
                    Console.WriteLine(tablaGasolinera[f, c]);
                }
            }
            Console.WriteLine();
        }
    }
}
