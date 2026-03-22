public static class Flota
{



    public static List<Barco> CrearFlota()
    {
        var flota = new List<Barco>();
        flota.Add(new Barco("Portaaviones", 5, "🛳️"));
        flota.Add(new Barco("Acorazado ", 4, "🚢"));
        flota.Add(new Barco("Destructor ", 3, "⛴️"));
        flota.Add(new Barco("Submarino ", 3, "🚤"));
        flota.Add(new Barco("Patrullera ", 2, "🛥️"));

        return flota;
    }

}

