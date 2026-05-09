using ApiJuegoBroma.Models;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Juego y Bromas",
        Version = "v1",
        Description = "API REST divertida con un juego de adivinar números, bromas y retos aleatorios."
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTodo", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("PermitirTodo");
app.UseDefaultFiles();
app.UseStaticFiles();

// Swagger habilitado siempre, incluso cuando se suba a Render u otro hosting.
app.UseSwagger();
app.UseSwaggerUI();

var random = new Random();
var partidas = new Dictionary<Guid, Partida>();

var bromas = new List<string>
{
    "¿Por qué el programador confundió Halloween con Navidad? Porque OCT 31 es igual a DEC 25.",
    "Mi código no tiene bugs, solo características sorpresa.",
    "¿Qué le dijo un bit al otro? Nos vemos en el bus.",
    "Un SQL entra a un bar, se acerca a dos mesas y pregunta: ¿puedo hacer JOIN?",
    "¿Por qué el WiFi terminó con el router? Porque sentía que ya no había conexión.",
    "El profesor dijo 'sin copiar', y mi teclado se puso nervioso."
};

var retos = new List<string>
{
    "Di tu nombre al revés sin trabarte.",
    "Haz una cara seria durante 10 segundos sin reírte.",
    "Inventa un nombre épico para una mascota imaginaria.",
    "Explica qué es una API como si hablaras con un niño de 5 años.",
    "Di tres lenguajes de programación en menos de 5 segundos.",
    "Haz como que estás cargando Windows 98."
};

app.MapGet("/api/saludo", () =>
{
    return Results.Ok(new
    {
        mensaje = "Bienvenido a la API Juego y Bromas 😎",
        instrucciones = "Usa /api/juego/nuevo para iniciar una partida o abre /swagger para probar todo."
    });
})
.WithTags("General")
.WithSummary("Devuelve un saludo de bienvenida.");

app.MapPost("/api/juego/nuevo", (NuevaPartidaRequest request) =>
{
    var minimo = request.Minimo <= 0 ? 1 : request.Minimo;
    var maximo = request.Maximo <= minimo ? minimo + 100 : request.Maximo;
    var intentosMaximos = request.IntentosMaximos <= 0 ? 7 : request.IntentosMaximos;

    var partida = new Partida
    {
        Id = Guid.NewGuid(),
        NumeroSecreto = random.Next(minimo, maximo + 1),
        Minimo = minimo,
        Maximo = maximo,
        IntentosMaximos = intentosMaximos,
        IntentosUsados = 0,
        Terminada = false,
        Ganada = false,
        FechaCreacion = DateTime.UtcNow
    };

    partidas[partida.Id] = partida;

    return Results.Ok(new NuevaPartidaResponse
    {
        Id = partida.Id,
        Mensaje = $"Partida creada. Adivina un número entre {minimo} y {maximo}.",
        Minimo = minimo,
        Maximo = maximo,
        IntentosMaximos = intentosMaximos
    });
})
.WithTags("Juego")
.WithSummary("Crea una nueva partida para adivinar un número secreto.");

app.MapPost("/api/juego/{id:guid}/intento", (Guid id, IntentoRequest request) =>
{
    if (!partidas.TryGetValue(id, out var partida))
    {
        return Results.NotFound(new { mensaje = "No existe una partida con ese ID." });
    }

    if (partida.Terminada)
    {
        return Results.BadRequest(new
        {
            mensaje = "Esta partida ya terminó. Crea una nueva partida.",
            ganada = partida.Ganada,
            numeroSecreto = partida.NumeroSecreto
        });
    }

    partida.IntentosUsados++;

    if (request.Numero == partida.NumeroSecreto)
    {
        partida.Terminada = true;
        partida.Ganada = true;

        return Results.Ok(new IntentoResponse
        {
            Mensaje = "¡Correcto! Ganaste la partida 🎉",
            Pista = "Le atinaste al número secreto.",
            IntentosUsados = partida.IntentosUsados,
            IntentosRestantes = partida.IntentosMaximos - partida.IntentosUsados,
            Terminada = true,
            Ganada = true
        });
    }

    if (partida.IntentosUsados >= partida.IntentosMaximos)
    {
        partida.Terminada = true;
        partida.Ganada = false;

        return Results.Ok(new IntentoResponse
        {
            Mensaje = $"Perdiste. El número secreto era {partida.NumeroSecreto} 😭",
            Pista = "Ya no te quedan intentos.",
            IntentosUsados = partida.IntentosUsados,
            IntentosRestantes = 0,
            Terminada = true,
            Ganada = false
        });
    }

    var diferencia = Math.Abs(request.Numero - partida.NumeroSecreto);
    var pistaCalor = diferencia switch
    {
        <= 3 => "Estás quemando, súper cerca 🔥",
        <= 10 => "Estás caliente, vas bien 👀",
        <= 25 => "Tibio, no estás tan lejos 🤔",
        _ => "Frío, estás bastante lejos 🧊"
    };

    var direccion = request.Numero < partida.NumeroSecreto
        ? "El número secreto es más alto."
        : "El número secreto es más bajo.";

    return Results.Ok(new IntentoResponse
    {
        Mensaje = "Número incorrecto.",
        Pista = $"{direccion} {pistaCalor}",
        IntentosUsados = partida.IntentosUsados,
        IntentosRestantes = partida.IntentosMaximos - partida.IntentosUsados,
        Terminada = false,
        Ganada = false
    });
})
.WithTags("Juego")
.WithSummary("Envía un intento para adivinar el número secreto.");

app.MapGet("/api/juego/{id:guid}", (Guid id) =>
{
    if (!partidas.TryGetValue(id, out var partida))
    {
        return Results.NotFound(new { mensaje = "No existe una partida con ese ID." });
    }

    return Results.Ok(new EstadoPartidaResponse
    {
        Id = partida.Id,
        Minimo = partida.Minimo,
        Maximo = partida.Maximo,
        IntentosMaximos = partida.IntentosMaximos,
        IntentosUsados = partida.IntentosUsados,
        IntentosRestantes = Math.Max(0, partida.IntentosMaximos - partida.IntentosUsados),
        Terminada = partida.Terminada,
        Ganada = partida.Ganada,
        FechaCreacion = partida.FechaCreacion
    });
})
.WithTags("Juego")
.WithSummary("Consulta el estado de una partida.");

app.MapGet("/api/bromas/aleatoria", () =>
{
    var broma = bromas[random.Next(bromas.Count)];
    return Results.Ok(new { broma });
})
.WithTags("Bromas")
.WithSummary("Devuelve una broma aleatoria.");

app.MapGet("/api/retos/aleatorio", () =>
{
    var reto = retos[random.Next(retos.Count)];
    return Results.Ok(new { reto });
})
.WithTags("Retos")
.WithSummary("Devuelve un reto aleatorio.");

app.Run();
