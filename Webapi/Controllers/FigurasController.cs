using Microsoft.AspNetCore.Mvc;

namespace Webapi.Controllers;

[ApiController]
[Route("[controller]")]

public class FigurasController : ControllerBase
{
    [HttpGet("cuadrado/area")]
    public IActionResult CuadradoArea()
    {
        Libreria.Figuras.Cuadrado cuadrado = new Libreria.Figuras.Cuadrado();
         
         
        return Ok();

}

}