using System.Collections.Generic;
using System.IO;
using ClosedXML.Excel;
using AutomotoresDelSur.ViewModels;

namespace AutomotoresDelSur.Services;

public class ReportService
{
    public byte[] GenerarExcelVehiculos(List<VehiculoDto> vehiculos)
    {
        using var libro = new XLWorkbook();
        var hoja = libro.Worksheets.Add("Inventario Vehículos");


        hoja.Cell(1, 1).Value = "Placa";
        hoja.Cell(1, 2).Value = "Marca";
        hoja.Cell(1, 3).Value = "Modelo";
        hoja.Cell(1, 4).Value = "Año";
        hoja.Cell(1, 5).Value = "Color";
        hoja.Cell(1, 6).Value = "Precio ($)";
        hoja.Cell(1, 7).Value = "Estado";

        hoja.Range("A1:G1").Style.Font.Bold = true;
        hoja.Range("A1:G1").Style.Fill.BackgroundColor = XLColor.FromHtml("#2572A9");
        hoja.Range("A1:G1").Style.Font.FontColor = XLColor.White;

        for (int i = 0; i < vehiculos.Count; i++)
        {
            var row = i + 2;
            hoja.Cell(row, 1).Value = vehiculos[i].Placa;
            hoja.Cell(row, 2).Value = vehiculos[i].Marca;
            hoja.Cell(row, 3).Value = vehiculos[i].Modelo;
            hoja.Cell(row, 4).Value = vehiculos[i].Ano;
            hoja.Cell(row, 5).Value = vehiculos[i].Color;
            hoja.Cell(row, 6).Value = vehiculos[i].Precio;
            hoja.Cell(row, 7).Value = vehiculos[i].Estado;
        }

        hoja.Columns().AdjustToContents();

        using var memoria = new MemoryStream();
        libro.SaveAs(memoria);
        return memoria.ToArray();
    }
}