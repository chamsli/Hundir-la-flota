public class Barco
{
    public string Nombre { get; }
    public int Tamanio { get; }
    string Emoji;
    int Impactos;
    List<Casilla> Casillas { get; }

    public Barco(string Nombre,int Tamanio)
    {
        this.Nombre=Nombre;
        this.Tamanio=Tamanio;
        Casillas = new List<Casilla>();

    }

    public void RecibirImpacto()
    {
        
    }
}