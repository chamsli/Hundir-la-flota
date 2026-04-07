using System.ComponentModel;

public class Tablero
{
    private Casilla[,] casillas;

   

    public Tablero()
    {
        casillas = new Casilla[10, 10];
        

        for (int f = 0; f < 10; f++)
        {
            for (int c = 0; c < 10; c++)
            {
                casillas[f, c] = new Casilla(f, c);
            }
        }
    }

    public Casilla ObtenerCasilla(int Fila, int Columna)
    {
        return casillas[Fila, Columna];
    }
    public bool PuedeColocar(Barco Barco, int Fila, int Columna, bool esHorizontal)
    {
        if (esHorizontal)
        {
            if (Columna + Barco.Tamanio > 10) return false;

        }
        else
        {
            if (Fila + Barco.Tamanio > 10) return false;
        }

        for (int i = 0; i < Barco.Tamanio; i++)
        {
            int f = esHorizontal ? Fila : Fila + i;
            int c = esHorizontal ? Columna + i : Columna;

            if (!casillas[Fila, Columna].EstaVacia) return false;

            if (!casillas[f, c].EstaVacia)
                return false;

            for (int df = -1; df <= 1; df++)
            {
                for (int dc = -1; dc <= 1; dc++)
                {
                    if (df == 0 && dc == 0) continue;
                    int nf = f + df;
                    int nc = c + dc;
                    if (nf >= 0 && nf < 10 && nc >= 0 && nc < 10)
                    {
                        if (!casillas[nf, nc].EstaVacia)
                            return false;
                    }
                }
            }

        }
        return true;

    }

    public void ColocarBarco(Barco Barco, int Fila, int Columna, bool esHorizontal)
    {
        if (!PuedeColocar(Barco, Fila, Columna, esHorizontal))
            throw new InvalidOperationException("No se puede colocar el barco en esa posición");
        for (int i = 0; i < Barco.Tamanio; i++)
        {
            int f = esHorizontal ? Fila : Fila + i;
            int c = esHorizontal ? Columna + i : Columna;
            casillas[f, c].Barco = Barco;
            Barco.Casillas.Add(casillas[f, c]);
        }

    }
    public ResultadoDisparo Disparar(int Fila, int Columna)
    {
        Casilla casilla = ObtenerCasilla(Fila, Columna);

        if (casilla.Disparada)
            return ResultadoDisparo.YaDisparado;

        casilla.Disparada=true;

        if(casilla.EstaVacia)
        return ResultadoDisparo.Agua;

        Barco barco = casilla.Barco!;
        barco.RecibirImpacto();

        if(barco.EstaHundido)return ResultadoDisparo.Hundido;
        else return ResultadoDisparo.Impacto;
    }

    public bool TodosHundidos
    {
        get
        {
            foreach (var casilla in casillas)
                if (casilla.Barco != null && !casilla.Barco.EstaHundido)
                    return false;
            return true;
        }
    }
    public int BarcosRestantes
    {
        get
        {
            var barcos = new HashSet<Barco>();
            foreach (var casilla in casillas)
                if (casilla.Barco != null && !casilla.Barco.EstaHundido)
                    barcos.Add(casilla.Barco);
            return barcos.Count;
        }
    }

}