# TP1-APIs-Olmedo-Joaquin

# API REST - Sistema de Mascotas

Proyecto individual para la materia Programación II. Implementa una API REST con ASP.NET Core para administrar un registro de mascotas (perros y gatos), sin persistencia en base de datos.

## Stack

- .NET / ASP.NET Core Web API
- C#
- Swagger para documentación y pruebas

## Modelo de datos

El proyecto usa herencia para modelar las mascotas:

- `mascota` (abstracta): agrupa los datos comunes a toda mascota — `Id`, `Nombre`, `Edad`.
- `Perro`: extiende `mascota` sumando `Raza`.
- `Gato`: extiende `mascota` sumando `Color`.

Los registros se guardan en una lista estática en memoria, cargada al iniciar la aplicación con datos de prueba (Firulais, Luna, Rocky y Michi).

## Endpoints

| Método | Ruta | Qué hace |
|---|---|---|
| GET | `/Mascota` | Lista todas las mascotas |
| GET | `/Mascota/{id}` | Busca una mascota por Id |
| POST | `/Mascota/perro` | Da de alta un perro |
| POST | `/Mascota/gato` | Da de alta un gato |
| PUT | `/Mascota/{id}` | Actualiza una mascota existente |
| DELETE | `/Mascota/{id}` | Borra una mascota |
| GET | `/Mascota/mayores-a/{edad}` | Filtra mascotas con edad mayor a la indicada |
| GET | `/Mascota/tipo/{tipo}` | Filtra mascotas por tipo (perro/gato) |

## Sobre el PUT

Para actualizar una mascota se usa una clase auxiliar, `MascotaActualizada`, que recibe los campos posibles (`Nombre`, `Edad`, `Raza`, `Color`). El controller identifica internamente si la mascota encontrada es un `Perro` o un `Gato` y aplica solo el atributo que corresponde.
