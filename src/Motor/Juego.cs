public class Juego
{
    private enum Fase { Colocacion, Batalla, Terminado }
    private Fase faseActual;
    private Jugador jugador;
    private Cpu cpu;
    private Renderizador render;

    public Juego()
    {
        render = new Renderizador();
        faseActual = Fase.Colocacion;
    }

    public void Iniciar()
    {
        render.MostrarBienvenida();
        jugador = new Jugador("Jugador");
        cpu = new Cpu("Cpu");

        // Fase de colocación

        ColocarFlotaJugador();
        cpu.ColocarFlotaAleatoria(Flota.CrearFlota());
        
        faseActual = Fase.Batalla;
        render.MostrarMensaje("¡Comienza la batalla!");
        // Bucle de batalla
        while (faseActual == Fase.Batalla)
        {
            if (!TurnoJugador()) break;
            if (faseActual != Fase.Batalla) break;

            // Turno de la CPU
            if (!TurnoCpu()) break;
        }
        bool ganóJugador = cpu.Tablero.TodosHundidos;
        render.MostrarResultadoFinal(ganóJugador, jugador);

    }

    private void ColocarFlotaJugador()
    {
        var barcos = Flota.CrearFlota();
        foreach (var barco in barcos)
        {
            bool colocado = false;
            while (!colocado)
            {
                render.MostrarTableroColocacion(jugador.Tablero, barco);
                var (Fila, Columna, esHorizontal) = render.PedirPosicion(barco);
                if (jugador.Tablero.PuedeColocar(barco, Fila, Columna, esHorizontal))
                {
                    jugador.Tablero.ColocarBarco(barco, Fila, Columna, esHorizontal);
                    colocado = true;
                }
                else
                {
                    render.MostrarMensaje("No se puede colocar ahí");
                }
            }
        }
    }

    private bool TurnoJugador()
    {
        render.MostrarTablerosBatalla(jugador.Tablero, cpu.Tablero, jugador);
        var (Fila, Columna) = render.PedirCoordenada();
        ResultadoDisparo resultado = cpu.Tablero.Disparar(Fila, Columna);
        jugador.RegistrarDisparo(resultado);
        render.MostrarResultadoDisparo(resultado, Fila, Columna);

        if (cpu.Tablero.TodosHundidos)
        {
            faseActual = Fase.Terminado;
            return false;
        }
        return true;
    }


    private bool TurnoCpu()
    {
        var (Fila, Columna) = cpu.ElegirObjetivo();
        ResultadoDisparo resultado = jugador.Tablero.Disparar(Fila, Columna);
        cpu.RegistrarDisparo(resultado);
        render.MostrarDisparoCpu(resultado, Fila, Columna);

        if (jugador.Tablero.TodosHundidos)
        {
            faseActual = Fase.Terminado;
            return false;
        }
        return true;
    }
}
