namespace ApiJuegoBroma.Models;

public class EstadoPartidaResponse
{
    public Guid Id { get; set; }
    public int Minimo { get; set; }
    public int Maximo { get; set; }
    public int IntentosMaximos { get; set; }
    public int IntentosUsados { get; set; }
    public int IntentosRestantes { get; set; }
    public bool Terminada { get; set; }
    public bool Ganada { get; set; }
    public DateTime FechaCreacion { get; set; }
}
