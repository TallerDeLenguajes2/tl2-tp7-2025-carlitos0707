using Microsoft.AspNetCore.Mvc;
using PresupuestosRepository;
using Productos;
using Presupuestos;

namespace tl2_tp7_2025_carlitos0707.Controllers;

[ApiController]
[Route("[controller]")]
public class PresupuestosController : ControllerBase
{
    PresupuestoRepository repositorio;

    private readonly ILogger<PresupuestosController> _logger;

    public PresupuestosController(ILogger<PresupuestosController> logger)
    {
        repositorio = new PresupuestoRepository();
        _logger = logger;
    }

    [HttpGet("GetAll")]

    public IActionResult GetAll()
    {
        List<Presupuesto> presupuestos = repositorio.GetAll();
        return Ok(presupuestos);
    }

    [HttpGet("GetPorId")]

    public IActionResult GetPorId(int id)
    {
        Presupuesto presupuesto = repositorio.ObtenerPorID(id);
        return Ok(presupuesto);
    }

    [HttpDelete("BorrarPorId")]
    public IActionResult BorrarPorId(int id)
    {
        repositorio.Eliminar(id);
        return Ok();
    }

    [HttpPost("AgregarProducto")]

    public IActionResult AgregarProducto(int idProducto,int idPresupuesto, int cantidad)
    {
        repositorio.AgregarProducto(idPresupuesto, idProducto, cantidad);
        return Ok();
    }
}
