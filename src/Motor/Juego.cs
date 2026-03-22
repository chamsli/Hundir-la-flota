public class Juego
{
    private Jugador jugador;
    private Cpu cpu;
    private Renderizador render;

    public Juego()
    {
        jugador = new Jugador("Jugador");
        cpu = new Cpu("Cpu");
        render = new Renderizador();
    }

    public void Iniciar()
    {
        render.MostrarBienvenida();
        Flota.CrearFlota();
    }
}