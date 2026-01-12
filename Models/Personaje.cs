using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PersonajesAvalonia.Models;

// Modelo
public class Personaje : INotifyPropertyChanged{
    
    // Declara y lanza el evento que avisa a la interfaz de usuario de que una propiedad ha cambiado para que los bindings se actualicen automáticamente.
    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    
    // Id
    public int Id { get; set; }

    // Nombre de personaje
    private string _nombre = "";
    public string Nombre{
        get => _nombre;
        set { _nombre = value; OnPropertyChanged(); }
    }

    // Nombre de personaje
    private string _armas = "";
    public string Armas{
        get => _armas;
        set { _armas = value; OnPropertyChanged(); }
    }

    // Estado de personaje
    private string _estado = "";
    public string Estado{
        get => _estado;
        set { _estado = value; OnPropertyChanged(); }
    }

    // Alineacion de personaje
    private string _alineacion = "";
    public string Alineacion{
        get => _alineacion;
        set { _alineacion = value; OnPropertyChanged(); }
    }

    // Nombre de personaje
    private string _aliados = "";
    public string Aliados{
        get => _aliados;
        set { _aliados = value; OnPropertyChanged(); }
    }

    // Enemigos de personaje
    private string _enemigos = "";
    public string Enemigos{
        get => _enemigos;
        set { _enemigos = value; OnPropertyChanged(); }
    }

    // Foto de personaje
    private byte[]? _foto;
    public byte[]? Foto{
        get => _foto;
        set { _foto = value; OnPropertyChanged(); }
    }
}