using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using AutomotoresDelSur.Data;
using AutomotoresDelSur.Services;
using AutomotoresDelSur.ViewModels;

namespace AutomotoresDelSur.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class ReportesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ReportService _reportService;

    public ReportesController(ApplicationDbContext context, ReportService reportService)
    {
        _context = context;
        _reportService = reportService;
    }

    [HttpGet("descargar-excel")]
    public async Task<IActionResult> DescargarExcel()
    {
        var vehiculos = await _context.Vehiculos
            .AsNoTracking()
            .Select(v => new VehiculoDto(v.IdVehiculo, v.Placa, v.Marca, v.Modelo, v.Ano, v.Color, v.Precio, v.Estado))
            .ToListAsync();

        var archivo = _reportService.GenerarExcelVehiculos(vehiculos);
        return File(archivo, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Reporte_Inventario_Vehiculos.xlsx");
    }


    [HttpGet("descargar-pdf")]
    public async Task<IActionResult> DescargarPdf()
    {
        var vehiculos = await _context.Vehiculos.AsNoTracking().ToListAsync();

        var pdfData = QuestPDF.Fluent.Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(30);
                page.Header().Text("Reporte de Inventario - Automotores Del Sur")
                    .FontSize(18).Bold().FontColor("#2572A9");

                page.Content().PaddingVertical(10).Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn();
                        c.RelativeColumn();
                        c.RelativeColumn();
                        c.ConstantColumn(80);
                    });

                    table.Header(h =>
                    {
                        h.Cell().Text("Marca / Modelo").Bold();
                        h.Cell().Text("Placa").Bold();
                        h.Cell().Text("Estado").Bold();
                        h.Cell().Text("Precio ($)").Bold();
                    });

                    foreach (var item in vehiculos)
                    {
                        table.Cell().Text($"{item.Marca} {item.Modelo}");
                        table.Cell().Text(item.Placa);
                        table.Cell().Text(item.Estado);
                        table.Cell().Text($"$ {item.Precio:N2}");
                    }
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Página ");
                    x.CurrentPageNumber();
                });
            });
        }).GeneratePdf();

        return File(pdfData, "application/pdf", "Reporte_Inventario_Vehiculos.pdf");
    }

    [HttpGet("datos-grafico")]
    public async Task<IActionResult> GetDatosGrafico()
    {
        var datos = await _context.Vehiculos
            .AsNoTracking()
            .GroupBy(v => v.Estado)
            .Select(g => new
            {
                Etiqueta = g.Key,
                Valor = g.Count()
            })
            .ToListAsync();

        return Ok(datos);
    }
}