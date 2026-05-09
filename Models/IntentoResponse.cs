namespace ApiJuegoBroma.Models;

public class IntentoResponse
{
    public string Mensaje { get; set; } = string.Empty;
    public string Pista { get; set; } = string.Empty;
    public int IntentosUsados { get; set; }
    public int IntentosRestantes { get; set; }
    public bool Terminada { get; set; }
    public bool Ganada { get; set; }
}
