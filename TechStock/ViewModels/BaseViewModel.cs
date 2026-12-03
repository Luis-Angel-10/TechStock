using System.ComponentModel;
using System.Runtime.CompilerServices;
using TechStock.Helpers;
using TechStock.Services;

namespace TechStock.ViewModels;

public abstract class BaseViewModel : INotifyPropertyChanged
{
    private bool _estaOcupado;
    private string _titulo = string.Empty;

    protected BaseViewModel(DialogoService dialogos)
    {
        Dialogos = dialogos;
    }

    protected DialogoService Dialogos { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool EstaOcupado
    {
        get => _estaOcupado;
        set
        {
            if (EstablecerPropiedad(ref _estaOcupado, value))
                OnPropertyChanged(nameof(NoEstaOcupado));
        }
    }

    public bool NoEstaOcupado => !EstaOcupado;

    public string Titulo
    {
        get => _titulo;
        set => EstablecerPropiedad(ref _titulo, value);
    }

    protected bool EstablecerPropiedad<T>(ref T campo, T valor, [CallerMemberName] string? propiedad = null)
    {
        if (EqualityComparer<T>.Default.Equals(campo, valor))
            return false;

        campo = valor;
        OnPropertyChanged(propiedad);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? propiedad = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propiedad));

    protected async Task<bool> EjecutarAsync(Func<Task> operacion)
    {
        if (EstaOcupado)
            return false;

        try
        {
            EstaOcupado = true;
            await operacion();
            return true;
        }
        catch (Exception ex)
        {
            await Dialogos.MostrarErrorAsync(MensajesError.Traducir(ex));
            return false;
        }
        finally
        {
            EstaOcupado = false;
        }
    }
}
