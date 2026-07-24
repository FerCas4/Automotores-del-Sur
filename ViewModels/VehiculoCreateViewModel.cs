using System.ComponentModel.DataAnnotations;

namespace AutomotoresDelSur.ViewModels;

public class VehiculoCreateViewModel
{
    [Required(ErrorMessage = "La placa es obligatoria.")]
    [StringLength(10, MinimumLength = 3, ErrorMessage = "La placa debe tener entre 3 y 10 caracteres.")]
    [Display(Name = "Placa / Patente")]
    public string Placa { get; set; } = string.Empty;

    [Required(ErrorMessage = "La marca es obligatoria.")]
    [StringLength(50, ErrorMessage = "La marca no puede superar los 50 caracteres.")]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "El modelo es obligatorio.")]
    [StringLength(50, ErrorMessage = "El modelo no puede superar los 50 caracteres.")]
    public string Modelo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El año es obligatorio.")]
    [Range(1900, 2026, ErrorMessage = "El año debe estar entre 1900 y 2026.")]
    [Display(Name = "Año")]
    public int Anio { get; set; }

    [Required(ErrorMessage = "El color es obligatorio.")]
    [StringLength(30, ErrorMessage = "El color no puede superar los 30 caracteres.")]
    public string Color { get; set; } = string.Empty;

    [Required(ErrorMessage = "El precio de compra es obligatorio.")]
    [Range(0.01, 999999.99, ErrorMessage = "El precio de compra debe ser un valor positivo.")]
    [Display(Name = "Precio de Compra")]
    public decimal PrecioCompra { get; set; }

    [Required(ErrorMessage = "El precio de venta es obligatorio.")]
    [Range(0.01, 999999.99, ErrorMessage = "El precio de venta debe ser un valor positivo.")]
    [Display(Name = "Precio de Venta")]
    public decimal Precio { get; set; }

    [Required(ErrorMessage = "Debe seleccionar el estado del vehículo.")]
    public string Estado { get; set; } = string.Empty;
}