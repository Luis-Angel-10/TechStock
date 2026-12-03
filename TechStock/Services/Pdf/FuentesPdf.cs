using System.Reflection;
using PdfSharp.Fonts;

namespace TechStock.Services.Pdf;

public sealed class FuentesPdf : IFontResolver
{
    public const string Familia = "OpenSans";

    private const string CaraNormal = "OpenSans-Regular";
    private const string CaraNegrita = "OpenSans-Semibold";

    private static readonly object Candado = new();
    private static bool _registrado;

    public static void Registrar()
    {
        lock (Candado)
        {
            if (_registrado)
                return;

            GlobalFontSettings.FontResolver = new FuentesPdf();
            _registrado = true;
        }
    }

    public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic) =>
        new(isBold ? CaraNegrita : CaraNormal, mustSimulateBold: false, mustSimulateItalic: isItalic);

    public byte[]? GetFont(string faceName)
    {
        var recurso = $"TechStock.Fonts.{faceName}.ttf";
        using var flujo = Assembly.GetExecutingAssembly().GetManifestResourceStream(recurso)
            ?? throw new InvalidOperationException($"No se encontró la fuente '{faceName}' para generar el PDF.");
        using var memoria = new MemoryStream();
        flujo.CopyTo(memoria);
        return memoria.ToArray();
    }
}
