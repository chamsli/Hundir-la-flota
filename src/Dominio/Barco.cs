public class Barco
{
    public string Nombre { get; }
    public int Tamanio { get; }
    private string Emoji;
    private int Impactos;
    public List<Casilla> Casillas { get; }

    public Barco(string Nombre,int Tamanio, string Emoji)
    {
        this.Nombre=Nombre;
        this.Tamanio=Tamanio;
        this.Emoji=Emoji;
        Impactos=0;
        Casillas = new List<Casilla>();

    }

    public void RecibirImpacto()
    {
        if (!EstaHundido)
        {
            Impactos++;
        }
       
    }
    public bool EstaHundido => Impactos >= Tamanio;

    public override string ToString()
    {
        return $"{Nombre} ({Tamanio}) {Emoji}";
    }
}