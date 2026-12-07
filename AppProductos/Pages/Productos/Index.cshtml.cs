using AppProductos.Models;
using AppProductos.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AppProductos.Pages.Productos;

public class IndexModel : PageModel
{
    private readonly ProductoService _servicio;

    public IndexModel(ProductoService servicio)
    {
        _servicio = servicio;
    }

    public List<Producto> Productos { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Busqueda { get; set; }

    public int TotalProductos { get; set; }

    public decimal ValorInventario { get; set; }

    public void OnGet()
    {
        Productos = _servicio.ObtenerTodos();

        TotalProductos = Productos.Count;
        ValorInventario = Productos.Sum(p => p.Precio * p.Cantidad);

        if (!string.IsNullOrWhiteSpace(Busqueda))
        {
            Productos = Productos
                .Where(p => p.Nombre.Contains(Busqueda.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}