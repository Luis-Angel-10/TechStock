namespace TechStock.Models;

public record ProgresoProcesamiento(
    int Procesados,
    int Total,
    int ConAlerta,
    decimal ValorAcumulado,
    TimeSpan Transcurrido)
{
    public double Fraccion => Total == 0 ? 0 : (double)Procesados / Total;
}

public record ResultadoRevision(
    int Numero,
    int Ronda,
    string Tipo,
    string Descripcion,
    string EstadoStock,
    decimal Valor,
    bool RequiereAtencion,
    int HiloId);

public record ResumenProcesamiento(
    int Procesados,
    int Total,
    int ConAlerta,
    decimal ValorTotal,
    bool Cancelado,
    TimeSpan Duracion);
