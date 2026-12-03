namespace TechStock.Services.Pdf;

public class ArchivoPdfService
{
    private const string TipoMime = "application/pdf";
    private const string Carpeta = "TechStock";

    public async Task<string> GuardarAsync(ArchivoPdf pdf)
    {
        try
        {
#if ANDROID
            return await GuardarEnAndroidAsync(pdf);
#else
            var carpeta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", Carpeta);
            Directory.CreateDirectory(carpeta);
            var ruta = Path.Combine(carpeta, pdf.NombreArchivo);
            await File.WriteAllBytesAsync(ruta, pdf.Contenido);
            return ruta;
#endif
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw new InvalidOperationException("No se pudo guardar el PDF en el dispositivo. Intente de nuevo.", ex);
        }
    }

    public async Task CompartirAsync(ArchivoPdf pdf)
    {
        try
        {
            var carpeta = Path.Combine(FileSystem.CacheDirectory, "pdf");
            Directory.CreateDirectory(carpeta);
            var ruta = Path.Combine(carpeta, pdf.NombreArchivo);
            await File.WriteAllBytesAsync(ruta, pdf.Contenido);

            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = pdf.Titulo,
                File = new ShareFile(ruta, TipoMime)
            });
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("No se pudo compartir el PDF. Intente de nuevo.", ex);
        }
    }

#if ANDROID
    private static async Task<string> GuardarEnAndroidAsync(ArchivoPdf pdf)
    {
        var contexto = Android.App.Application.Context;

        if (!OperatingSystem.IsAndroidVersionAtLeast(29))
        {
            var carpetaApp = contexto.GetExternalFilesDir(Android.OS.Environment.DirectoryDownloads)?.AbsolutePath
                ?? FileSystem.AppDataDirectory;
            var rutaApp = Path.Combine(carpetaApp, pdf.NombreArchivo);
            await File.WriteAllBytesAsync(rutaApp, pdf.Contenido);
            return rutaApp;
        }

        var resolver = contexto.ContentResolver
            ?? throw new InvalidOperationException("No se pudo acceder al almacenamiento del dispositivo.");

        var valores = new Android.Content.ContentValues();
        valores.Put(Android.Provider.MediaStore.IMediaColumns.DisplayName, pdf.NombreArchivo);
        valores.Put(Android.Provider.MediaStore.IMediaColumns.MimeType, TipoMime);
        valores.Put(Android.Provider.MediaStore.IMediaColumns.RelativePath,
            $"{Android.OS.Environment.DirectoryDownloads}/{Carpeta}");
        valores.Put(Android.Provider.MediaStore.IMediaColumns.IsPending, 1);

        var coleccion = Android.Provider.MediaStore.Downloads.ExternalContentUri
            ?? throw new InvalidOperationException("La carpeta Descargas no está disponible.");
        var uri = resolver.Insert(coleccion, valores)
            ?? throw new InvalidOperationException("No se pudo crear el archivo en Descargas.");

        try
        {
            await using (var salida = resolver.OpenOutputStream(uri)
                ?? throw new InvalidOperationException("No se pudo escribir el archivo en Descargas."))
            {
                await salida.WriteAsync(pdf.Contenido);
            }

            valores.Clear();
            valores.Put(Android.Provider.MediaStore.IMediaColumns.IsPending, 0);
            resolver.Update(uri, valores, null, null);
        }
        catch
        {
            resolver.Delete(uri, null, null);
            throw;
        }

        return $"Descargas/{Carpeta}/{pdf.NombreArchivo}";
    }
#endif
}
