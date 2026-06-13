using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inventario.API.Data;
using Inventario.API.Models;
using Microsoft.AspNetCore.Authorization;

namespace Inventario.API.Controllers
{
    // Indicamos que requiere autorización (comentado temporalmente para pruebas)
    // [Authorize]
    [Route("api/productos")] 
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly InventarioDbContext _context;

        // Inyectamos el contexto de la base de datos para interactuar con los datos
        public ProductosController(InventarioDbContext context)
        {
            _context = context;
        }

        // 1. Requisito: Endpoint para obtener la lista completa del inventario (GET)
        [HttpGet("inventario")]
        public async Task<ActionResult<IEnumerable<Producto>>> GetInventario()
        {
            // Retorna todos los productos registrados en la base de datos como una lista asíncrona
            return await _context.Productos.ToListAsync();
        }

        // 2. Requisito: Endpoint para registrar entradas o salidas de stock (POST)
        [HttpPost("movimiento")]
        public async Task<ActionResult<Producto>> RegistrarMovimiento(MovimientoRequest request)
        {
            // Buscamos el producto en la base de datos usando su ID
            var producto = await _context.Productos.FindAsync(request.ProductoId);
            
            // Si el producto no existe, retornamos un error 404
            if (producto == null)
                return NotFound(new { mensaje = "Producto no encontrado" });

            // Evaluamos si el movimiento es una entrada para sumar la cantidad al stock actual
            if (request.Tipo.ToLower() == "entrada")
            {
                producto.Cantidad += request.Cantidad;
            }
            // Evaluamos si es una salida validando primero que exista stock suficiente
            else if (request.Tipo.ToLower() == "salida")
            {
                if (producto.Cantidad < request.Cantidad)
                    return BadRequest(new { mensaje = "Stock insuficiente" });
                
                producto.Cantidad -= request.Cantidad;
            }
            // Si el tipo de movimiento no es ni entrada ni salida, devolvemos un error de petición incorrecta
            else
            {
                return BadRequest(new { mensaje = "Tipo de movimiento no válido (debe ser 'entrada' o 'salida')" });
            }

            // Guardamos los cambios permanentemente en la base de datos y retornamos el producto actualizado
            await _context.SaveChangesAsync();
            return Ok(producto);
        }
    }

    // Modelo auxiliar (DTO) que define la estructura esperada en el cuerpo de la petición HTTP
    public class MovimientoRequest
    {
        public int ProductoId { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }
}