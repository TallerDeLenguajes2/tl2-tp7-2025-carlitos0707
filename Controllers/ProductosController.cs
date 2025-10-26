using Microsoft.AspNetCore.Mvc;
using Productos;

namespace tl2_tp7_2025_carlitos0707.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductosController : ControllerBase
{
    ProductoRepository repositorio;

    private readonly ILogger<ProductosController> _logger;

    public ProductosController(ILogger<ProductosController> logger)
    {
        repositorio = new ProductoRepository();
        _logger = logger;
    }

    [HttpGet("GetAll")]

    public IActionResult GetAll()
    {
        List<Producto> productos = repositorio.GetAll();
        return Ok(productos);
    }

    [HttpGet("GetPorId")]

    public IActionResult GetPorId(int id)
    {
        Producto producto = repositorio.GetById(id);
        return Ok(producto);
    }

    [HttpDelete("BorrarPorId")]
    public IActionResult BorrarPorId(int id)
    {
        repositorio.Delete(id);
        return Ok();
    }

    [HttpPost("InsertarProducto")]

    public IActionResult InsertarProducto(Producto producto)
    {
        repositorio.Insertar(producto);
        return Ok();
    }
}
