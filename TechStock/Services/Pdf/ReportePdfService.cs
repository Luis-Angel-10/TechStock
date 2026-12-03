using System.Globalization;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using TechStock.Models;
using Color = MigraDoc.DocumentObjectModel.Color;
using Colors = MigraDoc.DocumentObjectModel.Colors;
using VerticalAlignment = MigraDoc.DocumentObjectModel.Tables.VerticalAlignment;

namespace TechStock.Services.Pdf;

public sealed record ArchivoPdf(string NombreArchivo, string Titulo, byte[] Contenido);

public class ReportePdfService
{
    private static readonly Color Primario = new(0x25, 0x63, 0xEB);
    private static readonly Color PrimarioSuave = new(0xDB, 0xEA, 0xFE);
    private static readonly Color TextoPrincipal = new(0x0F, 0x17, 0x2A);
    private static readonly Color TextoSecundario = new(0x64, 0x74, 0x8B);
    private static readonly Color Borde = new(0xE2, 0xE8, 0xF0);
    private static readonly Color FilaAlterna = new(0xF8, 0xFA, 0xFC);
    private static readonly Color Exito = new(0x16, 0xA3, 0x4A);
    private static readonly Color Peligro = new(0xDC, 0x26, 0x26);

    private const double AnchoUtilCm = 17;

    private static readonly NumberFormatInfo FormatoMxn = CrearFormatoMxn();

    static ReportePdfService() => FuentesPdf.Registrar();

    public ArchivoPdf GenerarProductosConCategoria(IReadOnlyList<ProductoCategoriaReporte> filas)
    {
        const string titulo = "Productos y categoría";
        return Generar(titulo, "ProductosCategoria", seccion =>
        {
            var totalExistencias = filas.Sum(f => f.Existencias);
            var valorTotal = filas.Sum(f => f.ValorInventario);

            AgregarIndicadores(seccion,
                ("Productos", Entero(filas.Count)),
                ("Existencias", $"{Entero(totalExistencias)} pzas"),
                ("Valor del inventario", Moneda(valorTotal)));

            var tabla = CrearTabla(seccion,
                ("#", 0.8, ParagraphAlignment.Center),
                ("Producto", 3.8, ParagraphAlignment.Left),
                ("Categoría", 3.0, ParagraphAlignment.Left),
                ("Tipo", 2.2, ParagraphAlignment.Left),
                ("Precio", 2.3, ParagraphAlignment.Right),
                ("Existencias", 1.9, ParagraphAlignment.Right),
                ("Valor total", 3.0, ParagraphAlignment.Right));

            for (var i = 0; i < filas.Count; i++)
            {
                var f = filas[i];
                AgregarFila(tabla, i, (i + 1).ToString(CultureInfo.InvariantCulture), f.Producto, f.Categoria, f.Tipo,
                    Moneda(f.Precio), Entero(f.Existencias), Moneda(f.ValorInventario));
            }

            AgregarFilaTotales(tabla, "Total", 4, Entero(totalExistencias), Moneda(valorTotal));
        });
    }

    public ArchivoPdf GenerarResumenPorCategoria(IReadOnlyList<ResumenCategoriaReporte> filas)
    {
        const string titulo = "Resumen por categoría";
        return Generar(titulo, "ResumenCategorias", seccion =>
        {
            var totalProductos = filas.Sum(f => f.TotalProductos);
            var totalExistencias = filas.Sum(f => f.TotalExistencias);
            var valorTotal = filas.Sum(f => f.ValorInventario);

            AgregarIndicadores(seccion,
                ("Categorías", Entero(filas.Count)),
                ("Productos", Entero(totalProductos)),
                ("Valor del inventario", Moneda(valorTotal)));

            var tabla = CrearTabla(seccion,
                ("Categoría", 5.6, ParagraphAlignment.Left),
                ("Productos", 2.2, ParagraphAlignment.Right),
                ("Piezas", 2.2, ParagraphAlignment.Right),
                ("Precio promedio", 3.3, ParagraphAlignment.Right),
                ("Valor del inventario", 3.7, ParagraphAlignment.Right));

            for (var i = 0; i < filas.Count; i++)
            {
                var f = filas[i];
                AgregarFila(tabla, i, f.Categoria, Entero(f.TotalProductos), Entero(f.TotalExistencias),
                    Moneda(f.PrecioPromedio), Moneda(f.ValorInventario));
            }

            AgregarFilaTotales(tabla, "Total", 0, Entero(totalProductos), Entero(totalExistencias), "—", Moneda(valorTotal));
        });
    }

    public ArchivoPdf GenerarMovimientos(IReadOnlyList<MovimientoInventario> filas)
    {
        const string titulo = "Movimientos de inventario";
        return Generar(titulo, "Movimientos", seccion =>
        {
            var entradas = filas.Where(m => m.EsEntrada).Sum(m => m.Cantidad);
            var salidas = filas.Where(m => !m.EsEntrada).Sum(m => m.Cantidad);
            var neto = entradas - salidas;

            AgregarIndicadores(seccion,
                ("Movimientos", Entero(filas.Count)),
                ("Entradas", $"+{Entero(entradas)} pzas"),
                ("Salidas", $"-{Entero(salidas)} pzas"),
                ("Variación neta", $"{ConSigno(neto)} pzas"));

            var tabla = CrearTabla(seccion,
                ("#", 0.8, ParagraphAlignment.Center),
                ("Fecha", 2.4, ParagraphAlignment.Left),
                ("Producto", 3.8, ParagraphAlignment.Left),
                ("Categoría", 2.8, ParagraphAlignment.Left),
                ("Tipo", 1.8, ParagraphAlignment.Left),
                ("Cantidad", 1.6, ParagraphAlignment.Right),
                ("Motivo", 3.8, ParagraphAlignment.Left));

            for (var i = 0; i < filas.Count; i++)
            {
                var m = filas[i];
                var fila = AgregarFila(tabla, i, (i + 1).ToString(CultureInfo.InvariantCulture),
                    m.Fecha.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture),
                    m.NombreProducto, m.NombreCategoria,
                    m.EsEntrada ? "Entrada" : "Salida",
                    m.CantidadConSigno,
                    string.IsNullOrWhiteSpace(m.Motivo) ? "—" : m.Motivo);

                var cantidad = fila.Cells[5].Format.Font;
                cantidad.Bold = true;
                cantidad.Color = m.EsEntrada ? Exito : Peligro;
            }

            AgregarFilaTotales(tabla, "Variación neta (piezas)", 4, ConSigno(neto), string.Empty);
        });
    }

    private static ArchivoPdf Generar(string titulo, string claveArchivo, Action<Section> agregarContenido)
    {
        var generado = DateTime.Now;
        var nombre = $"TechStock_{claveArchivo}_{generado:yyyyMMdd_HHmmss}.pdf";

        try
        {
            var documento = CrearDocumento(titulo);
            var seccion = CrearSeccion(documento, titulo, generado);
            agregarContenido(seccion);

            var renderizador = new PdfDocumentRenderer { Document = documento };
            renderizador.RenderDocument();

            using var memoria = new MemoryStream();
            renderizador.PdfDocument.Save(memoria, false);
            return new ArchivoPdf(nombre, $"TechStock · {titulo}", memoria.ToArray());
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"No se pudo generar el PDF del reporte «{titulo}». Intente de nuevo.", ex);
        }
    }

    private static Document CrearDocumento(string titulo)
    {
        var documento = new Document();
        documento.Info.Title = $"TechStock · {titulo}";
        documento.Info.Author = "TechStock";
        documento.Info.Subject = "Reporte de inventario";

        var normal = documento.Styles[StyleNames.Normal]!;
        normal.Font.Name = FuentesPdf.Familia;
        normal.Font.Size = 9;
        normal.Font.Color = TextoPrincipal;

        return documento;
    }

    private static Section CrearSeccion(Document documento, string titulo, DateTime generado)
    {
        var seccion = documento.AddSection();
        var pagina = seccion.PageSetup;
        pagina.PageFormat = PageFormat.A4;
        pagina.Orientation = Orientation.Portrait;
        pagina.PageWidth = Unit.FromMillimeter(210);
        pagina.PageHeight = Unit.FromMillimeter(297);
        pagina.LeftMargin = Unit.FromCentimeter(2);
        pagina.RightMargin = Unit.FromCentimeter(2);
        pagina.TopMargin = Unit.FromCentimeter(3.4);
        pagina.BottomMargin = Unit.FromCentimeter(2.2);
        pagina.HeaderDistance = Unit.FromCentimeter(1.2);
        pagina.FooterDistance = Unit.FromCentimeter(1);

        var marca = seccion.Headers.Primary.AddParagraph();
        marca.Format.TabStops.AddTabStop(Unit.FromCentimeter(AnchoUtilCm), TabAlignment.Right);
        var nombreApp = marca.AddFormattedText("TechStock");
        nombreApp.Font.Size = 18;
        nombreApp.Bold = true;
        nombreApp.Color = Primario;
        marca.AddTab();
        var fecha = marca.AddFormattedText(
            $"Generado: {generado.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)} h");
        fecha.Font.Size = 8.5;
        fecha.Color = TextoSecundario;

        var encabezado = seccion.Headers.Primary.AddParagraph();
        encabezado.Format.TabStops.AddTabStop(Unit.FromCentimeter(AnchoUtilCm), TabAlignment.Right);
        encabezado.Format.SpaceBefore = Unit.FromPoint(2);
        encabezado.Format.Borders.Bottom.Width = 1.2;
        encabezado.Format.Borders.Bottom.Color = Primario;
        encabezado.Format.Borders.DistanceFromBottom = Unit.FromPoint(5);
        var tituloTexto = encabezado.AddFormattedText($"Reporte: {titulo}");
        tituloTexto.Font.Size = 12;
        tituloTexto.Bold = true;
        encabezado.AddTab();
        var sistema = encabezado.AddFormattedText("Sistema de inventario");
        sistema.Font.Size = 8.5;
        sistema.Color = TextoSecundario;

        var pie = seccion.Footers.Primary.AddParagraph();
        pie.Format.Font.Size = 8;
        pie.Format.Font.Color = TextoSecundario;
        pie.Format.TabStops.AddTabStop(Unit.FromCentimeter(AnchoUtilCm), TabAlignment.Right);
        pie.Format.Borders.Top.Width = 0.5;
        pie.Format.Borders.Top.Color = Borde;
        pie.Format.Borders.DistanceFromTop = Unit.FromPoint(4);
        pie.AddText("TechStock · Importes en pesos mexicanos (MXN)");
        pie.AddTab();
        pie.AddText("Página ");
        pie.AddPageField();
        pie.AddText(" de ");
        pie.AddNumPagesField();

        return seccion;
    }

    private static void AgregarIndicadores(Section seccion, params (string Etiqueta, string Valor)[] indicadores)
    {
        var tabla = seccion.AddTable();
        tabla.Borders.Visible = false;
        tabla.TopPadding = Unit.FromPoint(6);
        tabla.BottomPadding = Unit.FromPoint(6);
        tabla.LeftPadding = Unit.FromPoint(8);
        tabla.RightPadding = Unit.FromPoint(8);
        tabla.Rows.LeftIndent = 0;

        var ancho = AnchoUtilCm / indicadores.Length;
        foreach (var _ in indicadores)
            tabla.AddColumn(Unit.FromCentimeter(ancho));

        var fila = tabla.AddRow();
        for (var i = 0; i < indicadores.Length; i++)
        {
            var celda = fila.Cells[i];
            celda.Shading.Color = PrimarioSuave;
            celda.Borders.Right.Width = i < indicadores.Length - 1 ? 4 : 0;
            celda.Borders.Right.Color = Colors.White;

            var etiqueta = celda.AddParagraph(indicadores[i].Etiqueta);
            etiqueta.Format.Font.Size = 8;
            etiqueta.Format.Font.Color = TextoSecundario;

            var valor = celda.AddParagraph(indicadores[i].Valor);
            valor.Format.Font.Size = 12;
            valor.Format.Font.Bold = true;
            valor.Format.Font.Color = Primario;
        }

        var espacio = seccion.AddParagraph();
        espacio.Format.SpaceAfter = Unit.FromPoint(10);
    }

    private static Table CrearTabla(Section seccion, params (string Titulo, double AnchoCm, ParagraphAlignment Alineacion)[] columnas)
    {
        var tabla = seccion.AddTable();
        tabla.Format.Font.Size = 8.5;
        tabla.Borders.Width = 0.5;
        tabla.Borders.Color = Borde;
        tabla.TopPadding = Unit.FromPoint(4);
        tabla.BottomPadding = Unit.FromPoint(4);
        tabla.LeftPadding = Unit.FromPoint(4);
        tabla.RightPadding = Unit.FromPoint(4);
        tabla.Rows.LeftIndent = 0;

        foreach (var (_, anchoCm, alineacion) in columnas)
            tabla.AddColumn(Unit.FromCentimeter(anchoCm)).Format.Alignment = alineacion;

        var encabezado = tabla.AddRow();
        encabezado.HeadingFormat = true;
        encabezado.Shading.Color = Primario;
        encabezado.VerticalAlignment = VerticalAlignment.Center;
        encabezado.Format.Font.Bold = true;
        encabezado.Format.Font.Color = Colors.White;
        for (var i = 0; i < columnas.Length; i++)
            encabezado.Cells[i].AddParagraph(columnas[i].Titulo);

        return tabla;
    }

    private static Row AgregarFila(Table tabla, int indice, params string[] valores)
    {
        var fila = tabla.AddRow();
        fila.VerticalAlignment = VerticalAlignment.Center;
        if (indice % 2 == 1)
            fila.Shading.Color = FilaAlterna;

        for (var i = 0; i < valores.Length; i++)
            fila.Cells[i].AddParagraph(valores[i]);

        return fila;
    }

    private static void AgregarFilaTotales(Table tabla, string etiqueta, int columnasFusionadas, params string[] valores)
    {
        var ultimaFilaDatos = tabla.Rows[tabla.Rows.Count - 1];
        if (!ultimaFilaDatos.HeadingFormat)
            ultimaFilaDatos.KeepWith = 1;

        var fila = tabla.AddRow();
        fila.Shading.Color = PrimarioSuave;
        fila.Format.Font.Bold = true;
        fila.VerticalAlignment = VerticalAlignment.Center;
        fila.Borders.Top.Width = 1;
        fila.Borders.Top.Color = Primario;

        var celdaEtiqueta = fila.Cells[0];
        celdaEtiqueta.MergeRight = columnasFusionadas;
        celdaEtiqueta.Format.Alignment = ParagraphAlignment.Left;
        celdaEtiqueta.AddParagraph(etiqueta);

        for (var i = 0; i < valores.Length; i++)
            fila.Cells[columnasFusionadas + 1 + i].AddParagraph(valores[i]);
    }

    private static string Moneda(decimal valor) => valor.ToString("C2", FormatoMxn);
    private static string Entero(int valor) => valor.ToString("N0", FormatoMxn);
    private static string ConSigno(int valor) => valor > 0 ? $"+{Entero(valor)}" : Entero(valor);

    private static NumberFormatInfo CrearFormatoMxn()
    {
        var formato = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
        formato.CurrencySymbol = "$";
        formato.CurrencyDecimalSeparator = ".";
        formato.CurrencyGroupSeparator = ",";
        formato.CurrencyPositivePattern = 0;
        formato.CurrencyNegativePattern = 1;
        formato.NumberDecimalSeparator = ".";
        formato.NumberGroupSeparator = ",";
        return formato;
    }
}
