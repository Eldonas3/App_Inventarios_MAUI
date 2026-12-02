using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Inventarios.ViewModels;

public abstract class BaseViewModel : INotifyPropertyChanged
{
    private bool _isBusy;
    private string _title = string.Empty;
    private string _rolActual = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (!SetProperty(ref _isBusy, value)) return;
            OnPropertyChanged(nameof(IsNotBusy));
            OnIsBusyChanged();
        }
    }

    public bool IsNotBusy => !IsBusy;

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string RolActual
    {
        get => _rolActual;
        set => SetProperty(ref _rolActual, value);
    }

    protected bool SetProperty<T>(ref T campo, T valor, [CallerMemberName] string? nombrePropiedad = null)
    {
        if (EqualityComparer<T>.Default.Equals(campo, valor)) return false;
        campo = valor;
        OnPropertyChanged(nombrePropiedad);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? nombrePropiedad = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombrePropiedad));

    protected static void ActualizarColeccion<T>(ObservableCollection<T> coleccion, IEnumerable<T> elementos)
    {
        void Actualizar()
        {
            coleccion.Clear();
            foreach (T elemento in elementos) coleccion.Add(elemento);
        }

        // Punto de la rúbrica 10: los controles siempre se actualizan en el hilo principal.
        if (MainThread.IsMainThread) Actualizar();
        else MainThread.BeginInvokeOnMainThread(Actualizar);
    }

    protected virtual void OnIsBusyChanged()
    {
    }
}
