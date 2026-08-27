using Microsoft.AspNetCore.Mvc;

namespace Testing.Controllers;

[ApiController]
[Route("[controller]")]
public class mascotaController : ControllerBase
{
  private static readonly List<mascota> Listamascotas = new ()
  {
        new Perro(1, "Firulais", 5, "Golden"),
        new Gato(2, "Luna", 3, "Blanco"),
        new Perro(3, "Rocky", 8, "Ovejero"),
        new Gato(4, "Michi", 10, "Negro")
  };

    private readonly ILogger<mascotaController> _logger;

    public mascotaController(ILogger<mascotaController> logger)
    {
        _logger = logger;
    }
    
    [HttpPost("perro")]
    public IActionResult CreatePerro([FromBody] Perro nuevoPerro)
    {
        Listamascotas.Add(nuevoPerro);
        return StatusCode(201, nuevoPerro); 
    }

    [HttpPost("gato")]
    public IActionResult CreateGato([FromBody] Gato NuevoGato)
    {
        Listamascotas.Add(NuevoGato);
        return StatusCode(201, NuevoGato); 
    }
    
    [HttpGet]
    public IActionResult GetTodas()
    {
        return Ok(Listamascotas);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        foreach (mascota P in Listamascotas)
        {
            if (P.Id == id)
            {
                return Ok(P);
            }
        }
        return NotFound("Mascota no encontrada");

    }

    [HttpPut("{id}")]
public IActionResult UpdateMascota(int id, [FromBody] MascotaActualizada mascotaActualizada)
{
    var mascota = Listamascotas.FirstOrDefault(m => m.Id == id);

    if (mascota == null)
        return NotFound("Mascota no encontrada");

    mascota.Nombre = mascotaActualizada.Nombre;
    mascota.Edad = mascotaActualizada.Edad;

    if (mascota is Perro perro)
    {
        perro.Raza = mascotaActualizada.Raza;
    }
    else if (mascota is Gato gato)
    {
        gato.Color = mascotaActualizada.Color;
    }

    return NoContent();
}


    [HttpDelete ("{id}")]
    public IActionResult Delete(int id)
    {
        foreach (mascota P in Listamascotas)
        {
            if(P.Id == id)
            {
                Listamascotas.Remove(P);
                return Ok("El mascota se eliminó correctamente");
            }
        }
        return NotFound ("No se encontró el mascota");
    }

    [HttpGet("mayores-a/{edad}")]
    public IActionResult GetMayoresA(int edad)
    {
    List<mascota> mascotasFiltradas = new List<mascota>();

    foreach (mascota m in Listamascotas)
    {
       if (m.Edad > edad)
        {
            mascotasFiltradas.Add(m);
        }
    }

    return Ok(mascotasFiltradas);
    }

    [HttpGet("tipo/{tipo}")]
    public IActionResult GetPorTipo(string tipo)
    {
    string tipoBuscado = tipo.ToLower();

    List<mascota> mascotasFiltradas = new List<mascota>();

   foreach (mascota m in Listamascotas)
    {
        if (tipoBuscado == "perro" && m is Perro)
        {
            mascotasFiltradas.Add(m);
        }
        else if (tipoBuscado == "gato" && m is Gato)
        {
            mascotasFiltradas.Add(m);
        }
    }

    if (mascotasFiltradas.Count == 0)
    {
        return BadRequest("Tipo no válido o no hay resultados. Ingrese 'perro' o 'gato'.");
    }

    return Ok(mascotasFiltradas);
    }
}

public class MascotaActualizada
{
    public string Nombre { get; set; } = string.Empty;
    public int Edad { get; set; }
    public string Raza { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
}