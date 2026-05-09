namespace ApiJuegoBroma.Models;

public class NuevaPartidaResponse
{
    public Guid Id { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public int Minimo { get; set; }
    public int Maximo { get; set; }
    public int IntentosMaximos { get; set; }
}
