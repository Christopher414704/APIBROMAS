namespace ApiJuegoBroma.Models;

public class NuevaPartidaRequest
{
    public int Minimo { get; set; } = 1;
    public int Maximo { get; set; } = 100;
    public int IntentosMaximos { get; set; } = 7;
}
