class Program
{
    static void Main()
    {
        Juego juego = new Juego();
        juego.Iniciar();
        Tablero Jugador = new();
        // Tablero Cpu = new();
        // Renderizador render = new Renderizador();
        // var barcosJugador = Flota.CrearFlota();
        // var barcosCpu = Flota.CrearFlota();

        // Jugador.ColocarBarco(barcosJugador[0], 1, 1, true);
        // Cpu.ColocarBarco(barcosCpu[1], 4, 2, false);

        // Cpu.Disparar(2, 4);
        // Cpu.Disparar(5, 5);







        // static void MostrarTablerosBatalla(Tablero propio, Tablero enemigo)
        // {
        //     string[] letras = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J" };

        //     Console.Write("      ");
        //     for (int c = 1; c <= 10; c++)
        //         Console.Write($"{c,3}");
        //     Console.Write("      ");
        //     for (int c = 1; c <= 10; c++)
        //         Console.Write($"{c,3}");
        //     Console.WriteLine();

        //     for (int f = 0; f < 10; f++)
        //     {
        //         Console.Write($"  {letras[f]}   ");
        //         for (int c = 0; c < 10; c++)
        //             ImprimirCasilla(propio.ObtenerCasilla(f, c), true);

        //         Console.Write($"      {letras[f]}   ");
        //         for (int c = 0; c < 10; c++)
        //             ImprimirCasilla(enemigo.ObtenerCasilla(f, c), false);

        //         Console.WriteLine();
        //     }
        // }

        // static void ImprimirCasilla(Casilla casilla, bool esProprio)
        // {
        //     if (casilla.EsImpacto)
        //     {
        //         if (casilla.Barco.EstaHundido)
        //             Console.Write("  #");
        //         else
        //             Console.Write("  X");
        //     }
        //     else if (casilla.EsAgua)
        //     {
        //         Console.Write("  ~");
        //     }
        //     else if (!casilla.EstaVacia && esProprio)
        //     {
        //         Console.Write("  S");
        //     }
        //     else
        //     {
        //         Console.Write("  .");
        //     }
        // }
    }
}