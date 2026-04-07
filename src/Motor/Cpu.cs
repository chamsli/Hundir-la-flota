public class Cpu : Jugador
{
    private List<(int fila, int columna)> objetivos;
    private int indiceObjetivo;
    public Cpu(string Nombre) : base(Nombre)
    {


        objetivos = new List<(int, int)>();
        for (int f = 0; f < 10; f++)
            for (int c = 0; c < 10; c++)
                objetivos.Add((f, c));

        // Barajar con Fisher-Yates
        Random rnd = new Random();
        for (int i = objetivos.Count - 1; i > 0; i--)
        {
            int j = rnd.Next(i + 1);
            (objetivos[i], objetivos[j]) = (objetivos[j], objetivos[i]);
        }
        indiceObjetivo = 0;}




    public void ColocarFlotaAleatoria(List<Barco> barcos)
    {
        Random rnd = new Random();
        foreach (var barco in barcos)
        {
            bool colocado = false;
            while (!colocado)
            {
                int fila = rnd.Next(10);
                int columna = rnd.Next(10);
                bool esHorizontal = rnd.Next(2) == 0;
                if (Tablero.PuedeColocar(barco, fila, columna, esHorizontal))
                {
                    Tablero.ColocarBarco(barco, fila, columna, esHorizontal);
                    colocado = true;
                }
            }
        }

    }

    public (int fila, int columna) ElegirObjetivo()
    {
        if (indiceObjetivo >= objetivos.Count)
            throw new InvalidOperationException("No quedan objetivos");
        var objetivo = objetivos[indiceObjetivo];
        indiceObjetivo++;
        return objetivo;
    }
}

