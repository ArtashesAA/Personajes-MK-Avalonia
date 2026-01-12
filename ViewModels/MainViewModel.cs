using System;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using PersonajesAvalonia.Models;
using PersonajesAvalonia.Services;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;

namespace PersonajesAvalonia.ViewModels;

public class MainViewModel : INotifyPropertyChanged{
    // Lista de personajes
    private readonly List<Personaje> _personajes;

    // Índice de personaje
    private int _indice;

    // Modo nuevo/actualizar personaje
    private bool _modoEdicion;

    // Personaje actual
    private Personaje? _actual;   

    // Si se muestran los botones nom 
    public bool MostrarBotonesNormales => !ModoEdicion;
    public bool MostrarBotonesEdicion => ModoEdicion;

    // Evento para comprobar cambios
    public event PropertyChangedEventHandler? PropertyChanged;

    // Ayuda a lanzar el evento sin repetir código.
    private void OnPropertyChanged([CallerMemberName] string? name = null){
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
    
    // Comprueba si PuedeAceptar puede cambiar de estado 
    private void Actual_PropertyChanged(object? sender, PropertyChangedEventArgs e) {
        OnPropertyChanged(nameof(PuedeAceptar));
    }

    // Comprueba si el personaje cambia
    public Personaje? Actual{
        // Estado actual
        get => _actual;

        set{
            if (_actual != null)
                _actual.PropertyChanged -= Actual_PropertyChanged;
            
            // Actualiza el valor con el nuevo estado asignado.
            _actual = value;

            // Avisa que ha habido un cambio
            if (_actual != null)
                _actual.PropertyChanged += Actual_PropertyChanged;

            OnPropertyChanged();
            OnPropertyChanged(nameof(PuedeAceptar));
            OnPropertyChanged(nameof(FotoActual));
        }
    }
    
    // Modo de edición
    public bool ModoEdicion{
        // Estado actual
        get => _modoEdicion;

        set{
            // Actualiza el valor con el nuevo estado asignado.
            _modoEdicion = value;

            // Avisa que ha habido un cambio
            OnPropertyChanged();

            // Ha cambiado el estado a MostrarBotonesNormales
            OnPropertyChanged(nameof(MostrarBotonesNormales));

            // Ha cambiado el estado a MostrarBotonesEdicion
            OnPropertyChanged(nameof(MostrarBotonesEdicion));
        }
    }
    
    
    public bool PuedeAceptar
    {
        get
        {
            if (Actual == null) return false;

            return
                !string.IsNullOrWhiteSpace(Actual.Nombre) &&
                !string.IsNullOrWhiteSpace(Actual.Armas) &&
                !string.IsNullOrWhiteSpace(Actual.Estado) &&
                !string.IsNullOrWhiteSpace(Actual.Alineacion) &&
                !string.IsNullOrWhiteSpace(Actual.Aliados) &&
                !string.IsNullOrWhiteSpace(Actual.Enemigos);
        }
    }
  
    // Comandos de botones
    public ICommand NuevoPersonajeCommand { get; }
    public ICommand ActualizarPersonajeCommand { get; }
    public ICommand BorrarPersonajeCommand { get; }
    public ICommand SiguienteCommand { get; }
    public ICommand AnteriorCommand { get; }
    public ICommand AceptarCommand { get; }
    public ICommand CancelarCommand { get; }
    public ICommand SeleccionarImagenCommand { get; }
    
    // Foto actual
    public Bitmap? FotoActual{
        get{
            // Si la foto actual tiene un valor
            if (Actual?.Foto != null && Actual.Foto.Length > 0){
                using var ms = new MemoryStream(Actual.Foto);
                return new Bitmap(ms);
            }

            // Si NO tiene foto → imagen por defecto
            var uri = new Uri("avares://PersonajesAvalonia/Assets/dragon.jpg");
            var assetLoader = AvaloniaLocator.Current.GetService<IAssetLoader>();
            using var asset = assetLoader!.Open(uri);
            return new Bitmap(asset);
        }
    }

    public MainViewModel(){
        // Declara el repositorio
        var repo = new PersonajeRepository();

        // Obtiene todos los personajes
        _personajes = repo.ObtenerTodos();

        // Índice
        _indice = 0;

        // Personaje actual
        Actual = _personajes[_indice];

        // Pasar a siguiente personaje
        SiguienteCommand = new SimpleCommand(() =>{
            // Si el indice es menor al numero de personajes -1
            if (_indice < _personajes.Count - 1){
                // Suma uno al indice
                _indice++;

                // El actual se convierte el personaje con el indice 
                Actual = _personajes[_indice];
            }
        });

        // Regresar a personaje anterior
        AnteriorCommand = new SimpleCommand(() =>{
            // Si el índice es mayor que 0
            if (_indice > 0){
                // Resta 1 al indice
                _indice--;

                // El actual se convierte el personaje con el indice 
                Actual = _personajes[_indice];
            }
        });
        
        // Crear nuevo personaje
        NuevoPersonajeCommand = new SimpleCommand(() =>{
            // Crea un nuevo personaje
            var nuevo = new Personaje{
                Nombre = "",
                Armas = "",
                Estado = "",
                Alineacion = "",
                Aliados = "",
                Enemigos = "",
                Foto = null
            };

            // Añade el personaje a la lista
            _personajes.Add(nuevo);

            // El indice se convierte en el numero de personajes -1
            _indice = _personajes.Count - 1;

            // El actual se convierte el nuevo
            Actual = nuevo;

            // El modo de edición se convierte en true
            ModoEdicion = true;
        });
        
        // Actualiza los personajes
        ActualizarPersonajeCommand = new SimpleCommand(() =>{
            // Declara el repositorio
            var repo = new PersonajeRepository();

            // Actualiza el personaje actual
            repo.ActualizarPersonaje(Actual);

            // El modo de edición se convierte en true
            ModoEdicion = true;
        });
        
        // Borra el personaje actual
        BorrarPersonajeCommand = new SimpleCommand(() =>{
            // Si el personaje actual no es null
            if (Actual != null){
                // Borra el personaje con el indice actual
                _personajes.RemoveAt(_indice);
                
                // Si el numero de personajes es 0
                if (_personajes.Count == 0){
                    // El actual se convierte en null
                    Actual = null;

                    // El indice se convierte en -1
                    _indice = -1;
                }
                else{
                    // Si el indice es mayor o igual que el número de personajes
                    if (_indice >= _personajes.Count){
                        // El índice se convierte en el número de personajes -1
                        _indice = _personajes.Count - 1;
                    }
                    // El actual se convierte en el personaje con el índice actual
                    Actual = _personajes[_indice];
                }
            }
        });
        
        // Comando para aceptar Nuevo/Actualizar personaje
        AceptarCommand = new SimpleCommand(() =>{
            // Declara repositorio
            var repo = new PersonajeRepository();

            // Actualiza el personaje actual
            repo.ActualizarPersonaje(Actual);

            // El modo de edición se convierte en false
            ModoEdicion = false;
        });

        // Comando para cancelar Nuevo/Actualizar personaje
        CancelarCommand = new SimpleCommand(() =>{
            // Declara repositorio
            var repo = new PersonajeRepository();
            
            /*
                actualiza el personaje en la posición actual de la lista con los datos más recientes del repositorio, usando el
                Id como referencia y manteniendo el valor actual si no se encuentra ninguna coincidencia.
            */
            _personajes[_indice] = repo.ObtenerTodos().FirstOrDefault(p => p.Id == Actual?.Id) ?? Actual!;
            
            // El actual se convierte en el personaje con el id actual
            Actual = _personajes[_indice];

            // El modo de edición se convierte en false
            ModoEdicion = false;
        });

        // Botón seleccionar imagen
        SeleccionarImagenCommand = new SimpleCommand(async () =>{
            if (Application.Current?.ApplicationLifetime
                    is not IClassicDesktopStyleApplicationLifetime desktop ||
                desktop.MainWindow == null)
                return;

            // Abre ventana
            var dialog = new OpenFileDialog{
                // Título
                Title = "Seleccionar imagen",

                // No permite múltiples archivos
                AllowMultiple = false,

                // Solo permite jpg jpeg o png
                Filters ={
                    new FileDialogFilter{
                        Name = "Imágenes",
                        Extensions = { "jpg", "jpeg", "png" }
                    }
                }
            };

            // Abre la ventana de selección de archivos de forma asíncrona
            var result = await dialog.ShowAsync(desktop.MainWindow);

            // Verifica que el usuario ha seleccionado algo
            if (result != null && result.Length > 0){
                // Localización del archivo
                var filePath = result[0];

                // Lee el archivo
                Actual!.Foto = File.ReadAllBytes(filePath);

                // Notifica a la interfaz de usuario que la propiedad FotoActual ha cambiado
                OnPropertyChanged(nameof(FotoActual));
            }
        });
    }
}