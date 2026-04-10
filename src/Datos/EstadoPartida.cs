public class EstadoPartida
{
    public string NombreJugador { get; set; }
    public int DisparosJugador { get; set; }
    public int AciertosJugador { get; set; }
    public int FallosJugador { get; set; }
    public List<BarcoGuardado> BarcosJugador { get; set; } = new();
    public List<BarcoGuardado> BarcosCpu { get; set; } = new();
    public List<DisparoGuardado> DisparosJugadorSobreCpu { get; set; } = new();
    public List<DisparoGuardado> DisparosCpuSobreJugador { get; set; } = new();
    public bool TurnoJugador { get; set; }
    public List<Coordenada> ObjetivosCpuCompletos { get; set; } = new();
    public int IndiceObjetivoCpu { get; set; }
}

public class BarcoGuardado
{
    public string Nombre { get; set; }
    public int Tamanio { get; set; }
    public List<Coordenada> Casillas { get; set; } = new();
    public int ImpactosRecibidos { get; set; }
}

public class Coordenada { public int Fila { get; set; } public int Columna { get; set; } }

public class DisparoGuardado { public int Fila { get; set; } public int Columna { get; set; } }