using TechStock.Helpers;

namespace TechStock.Models;

public static class ConvertidorDto
{
    public static ProductoDto ADto(this ElementoInventario producto) => new()
    {
        Id = producto.Id,
        CategoriaId = producto.CategoriaId,
        NombreCategoria = producto.NombreCategoria,
        Tipo = producto.CodigoTipo,
        Nombre = producto.Nombre,
        Descripcion = producto.Descripcion,
        Precio = producto.Precio,
        Existencias = producto.Existencias,
        GarantiaMeses = (producto as ProductoElectronico)?.GarantiaMeses,
        Compatibilidad = (producto as Accesorio)?.Compatibilidad,
        EspecificacionTecnica = (producto as Componente)?.EspecificacionTecnica,
        FechaCreacion = producto.FechaCreacion
    };

    public static ElementoInventario AModelo(this ProductoDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Tipo) || ProductoFactory.Tipos.All(t => t.Codigo != dto.Tipo))
            throw new ArgumentException("El tipo de producto debe ser ELECTRONICO, ACCESORIO o COMPONENTE.");

        var producto = ProductoFactory.Crear(dto.Tipo);
        var errores = new List<string>();

        ValidadorHelper.IntentarAsignar(() => producto.Id = dto.Id, errores);
        ValidadorHelper.IntentarAsignar(() => producto.Nombre = dto.Nombre, errores);
        ValidadorHelper.IntentarAsignar(() => producto.Descripcion = dto.Descripcion ?? string.Empty, errores);
        ValidadorHelper.IntentarAsignar(() => producto.Precio = dto.Precio, errores);
        ValidadorHelper.IntentarAsignar(() => producto.Existencias = dto.Existencias, errores);
        ValidadorHelper.IntentarAsignar(() => producto.CategoriaId = dto.CategoriaId, errores);
        producto.NombreCategoria = dto.NombreCategoria;
        if (dto.FechaCreacion is { } fecha && fecha != default)
            producto.FechaCreacion = fecha;

        switch (producto)
        {
            case ProductoElectronico electronico:
                ValidadorHelper.IntentarAsignar(() => electronico.GarantiaMeses = dto.GarantiaMeses ?? 0, errores);
                break;
            case Accesorio accesorio:
                ValidadorHelper.IntentarAsignar(() => accesorio.Compatibilidad = dto.Compatibilidad ?? string.Empty, errores);
                break;
            case Componente componente:
                ValidadorHelper.IntentarAsignar(() => componente.EspecificacionTecnica = dto.EspecificacionTecnica ?? string.Empty, errores);
                break;
        }

        LanzarSiHayErrores(errores);
        return producto;
    }

    public static CategoriaDto ADto(this Categoria categoria) => new()
    {
        Id = categoria.Id,
        Nombre = categoria.Nombre,
        Descripcion = categoria.Descripcion,
        CantidadProductos = categoria.CantidadProductos,
        FechaCreacion = categoria.FechaCreacion
    };

    public static Categoria AModelo(this CategoriaDto dto)
    {
        var categoria = new Categoria();
        var errores = new List<string>();

        ValidadorHelper.IntentarAsignar(() => categoria.Id = dto.Id, errores);
        ValidadorHelper.IntentarAsignar(() => categoria.Nombre = dto.Nombre, errores);
        ValidadorHelper.IntentarAsignar(() => categoria.Descripcion = dto.Descripcion ?? string.Empty, errores);
        ValidadorHelper.IntentarAsignar(() => categoria.CantidadProductos = dto.CantidadProductos, errores);
        if (dto.FechaCreacion is { } fecha && fecha != default)
            categoria.FechaCreacion = fecha;

        LanzarSiHayErrores(errores);
        return categoria;
    }

    public static MovimientoDto ADto(this MovimientoInventario movimiento) => new()
    {
        Id = movimiento.Id,
        ProductoId = movimiento.ProductoId,
        Tipo = movimiento.Tipo,
        Cantidad = movimiento.Cantidad,
        Motivo = movimiento.Motivo,
        Fecha = movimiento.Fecha,
        NombreProducto = movimiento.NombreProducto,
        NombreCategoria = movimiento.NombreCategoria
    };

    public static MovimientoInventario AModelo(this MovimientoDto dto)
    {
        var movimiento = new MovimientoInventario();
        var errores = new List<string>();

        ValidadorHelper.IntentarAsignar(() => movimiento.Id = dto.Id, errores);
        ValidadorHelper.IntentarAsignar(() => movimiento.ProductoId = dto.ProductoId, errores);
        ValidadorHelper.IntentarAsignar(() => movimiento.Tipo = dto.Tipo, errores);
        ValidadorHelper.IntentarAsignar(() => movimiento.Cantidad = dto.Cantidad, errores);
        ValidadorHelper.IntentarAsignar(() => movimiento.Motivo = dto.Motivo ?? string.Empty, errores);
        movimiento.Fecha = dto.Fecha ?? default;
        movimiento.NombreProducto = dto.NombreProducto;
        movimiento.NombreCategoria = dto.NombreCategoria;

        LanzarSiHayErrores(errores);
        return movimiento;
    }

    private static void LanzarSiHayErrores(List<string> errores)
    {
        if (errores.Count > 0)
            throw new ArgumentException(ValidadorHelper.Unir(errores));
    }
}
