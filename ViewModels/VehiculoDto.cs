namespace AutomotoresDelSur.ViewModels;

public record VehiculoDto(
    int Id,
    string Placa,
    string Marca,
    string Modelo,
    int Ano,
    string Color,
    decimal Precio,
    string Estado
);