# API Juego y Bromas

Proyecto básico en ASP.NET Core con API REST, Swagger y una web sencilla.

## ¿Qué hace?

Incluye una API divertida con:

- Juego de adivinar el número.
- Bromas aleatorias.
- Retos aleatorios.
- Página web básica en `wwwroot/index.html`.
- Swagger habilitado en `/swagger`.

## Requisitos

- .NET 8 SDK instalado.

## Ejecutar localmente

```bash
dotnet restore
dotnet run
```

Luego abre en el navegador la URL que aparezca en la terminal.

Ejemplo:

```text
http://localhost:5000
```

Swagger:

```text
http://localhost:5000/swagger
```

## Endpoints principales

### Saludo

```http
GET /api/saludo
```

### Crear partida

```http
POST /api/juego/nuevo
```

Body:

```json
{
  "minimo": 1,
  "maximo": 100,
  "intentosMaximos": 7
}
```

### Enviar intento

```http
POST /api/juego/{id}/intento
```

Body:

```json
{
  "numero": 50
}
```

### Ver estado de partida

```http
GET /api/juego/{id}
```

### Broma aleatoria

```http
GET /api/bromas/aleatoria
```

### Reto aleatorio

```http
GET /api/retos/aleatorio
```

## Ejecutar con Docker

```bash
docker build -t api-juego-broma .
docker run -p 10000:10000 api-juego-broma
```

Luego abre:

```text
http://localhost:10000
```

Swagger:

```text
http://localhost:10000/swagger
```

## Subir a Render

Este proyecto ya incluye `Dockerfile`, por lo que puede subirse a GitHub y luego desplegarse en Render como Web Service usando Docker.
