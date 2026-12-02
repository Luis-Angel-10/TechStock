namespace TechStock.API.Data;

public static class ConsultasJoin
{
    public const string ProductosConCategoria = """
        SELECT p.id, p.nombre AS producto, p.tipo, c.nombre AS categoria,
               p.precio, p.existencias, p.precio * p.existencias AS valor_inventario
        FROM productos p
        INNER JOIN categorias c ON c.id = p.categoria_id
        ORDER BY c.nombre, p.nombre
        """;

    public const string ResumenPorCategoria = """
        SELECT c.id, c.nombre AS categoria,
               COUNT(p.id) AS total_productos,
               COALESCE(SUM(p.existencias), 0) AS total_existencias,
               COALESCE(SUM(p.precio * p.existencias), 0) AS valor_inventario,
               COALESCE(AVG(p.precio), 0) AS precio_promedio
        FROM categorias c
        LEFT JOIN productos p ON p.categoria_id = c.id
        GROUP BY c.id, c.nombre
        ORDER BY valor_inventario DESC
        """;

    public const string MovimientosDetallados = """
        SELECT m.id, m.producto_id, m.tipo, m.cantidad, m.motivo, m.fecha,
               p.nombre AS nombre_producto,
               c.nombre AS nombre_categoria
        FROM movimientos_inventario m
        INNER JOIN productos  p ON p.id = m.producto_id
        INNER JOIN categorias c ON c.id = p.categoria_id
        """;

    public const string OrdenMovimientos = "m.fecha DESC, m.id DESC";
}
