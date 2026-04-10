public class Renderizador
{
    public void MostrarBienvenida()
    {
        Console.Clear();
        Console.WriteLine("HUNDIR LA FLOTA");

    }
    public void MostrarMensaje(string mensaje)
    {
        Console.WriteLine(mensaje);
    }

    public void MostrarTableroColocacion(Tablero tablero, Barco barcoActual)
    {
        Console.Clear();
        Console.WriteLine("--- Colocación de barcos ---");
        if (barcoActual != null)
            Console.WriteLine($"Colocando: {barcoActual.Nombre} (tamaño {barcoActual.Tamanio})");
        MostrarTablero(tablero, true);
    }
    public void MostrarTablerosBatalla(Tablero propio, Tablero enemigo, Jugador jugador)
    {
        Console.Clear();
        Console.WriteLine($"=== BATALLA - {jugador.Nombre} vs CPU ===");
        Console.WriteLine("Tu tablero:                     Tablero enemigo:");
        MostrarTablero(propio, false);
        Console.WriteLine();
        MostrarTablero(enemigo, false);
        Console.WriteLine($"\nDisparos: {jugador.Disparos}  Aciertos: {jugador.Aciertos}  Fallos: {jugador.Fallos}  Precisión: {jugador.Precision:F1}%");
        Console.WriteLine($"Barcos enemigos restantes: {enemigo.BarcosRestantes}");
    }

    private void MostrarTablero(Tablero tablero, bool mostrarBarcos)
    {
        string[] letras = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J" };
        Console.Write("      ");
        for (int c = 1; c <= 10; c++) Console.Write($"{c,3}");
        Console.WriteLine();

        for (int f = 0; f < 10; f++)
        {
            Console.Write($"  {letras[f]}   ");
            for (int c = 0; c < 10; c++)
            {
                var casilla = tablero.ObtenerCasilla(f, c);
                ImprimirCasilla(casilla, mostrarBarcos);
            }
            Console.WriteLine();
        }
    }

    static void ImprimirCasilla(Casilla casilla, bool esProprio)
    {
        if (casilla.EsImpacto)
        {
            if (casilla.Barco.EstaHundido)
                Console.Write("  #");
            else
                Console.Write("  X");
        }
        else if (casilla.EsAgua)
        {
            Console.Write("  ~");
        }
        else if (!casilla.EstaVacia && esProprio)
        {
            Console.Write("  S");
        }
        else
        {
            Console.Write("  .");
        }
    }
    public (int fila, int columna) PedirCoordenada()
    {
        Console.Write("Coordenada (ej. B7): ");
        string input = Console.ReadLine().ToUpper();
        char letra = input[0];
        int fila = letra - 'A';
        int columna = int.Parse(input.Substring(1)) - 1;
        return (fila, columna);
    }

    public (int fila, int columna, bool esHorizontal) PedirPosicion(Barco barco)
    {
        Console.WriteLine($"Coloca tu {barco.Nombre} (tamaño {barco.Tamanio})");
        Console.Write("Fila (A-J): ");
        char letra = Console.ReadLine().ToUpper()[0];
        int fila = letra - 'A';
        Console.Write("Columna (1-10): ");
        int columna = int.Parse(Console.ReadLine()) - 1;
        Console.Write("Orientación (H/V): ");
        bool esHorizontal = Console.ReadLine().ToUpper() == "H";
        return (fila, columna, esHorizontal);
    }

    public void MostrarResultadoDisparo(ResultadoDisparo resultado, int fila, int columna)
    {
        char letra = (char)('A' + fila);
        int num = columna + 1;
        string msg = resultado switch
        {
            ResultadoDisparo.Agua => $"¡Agua! ({letra}{num})",
            ResultadoDisparo.Impacto => $"¡Impacto! ({letra}{num})",
            ResultadoDisparo.Hundido => $"¡Hundido! ({letra}{num})",
            _ => ""
        };
        Console.WriteLine(msg);
        Console.ReadKey();
    }

    public void MostrarDisparoCpu(ResultadoDisparo resultado, int fila, int columna)
    {
        char letra = (char)('A' + fila);
        int num = columna + 1;
        string msg = resultado switch
        {
            ResultadoDisparo.Agua => $"La CPU disparó a {letra}{num} y falló.",
            ResultadoDisparo.Impacto => $"La CPU acertó en {letra}{num}.",
            ResultadoDisparo.Hundido => $"¡La CPU hundió tu barco en {letra}{num}!",
            _ => ""
        };
        Console.WriteLine(msg);
        Console.ReadKey();
    }

    public void MostrarResultadoFinal(bool ganaJugador, Jugador jugador)
    {
        Console.Clear();
        if (ganaJugador)
            Console.WriteLine($"¡Enhorabuena, {jugador.Nombre}! ¡Has ganado!");
        else
            Console.WriteLine("La CPU te ha derrotado...");
        Console.WriteLine($"Disparos: {jugador.Disparos}");
        Console.WriteLine($"Aciertos: {jugador.Aciertos}");
        Console.WriteLine($"Precisión: {jugador.Precision:F1}%");
        Console.ReadKey();
    }
}