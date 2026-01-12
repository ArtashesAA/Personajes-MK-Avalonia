using System;
using System.Windows.Input;

public class SimpleCommand : ICommand{
    // Define lo que se ejecutará cuando se pulse el botón.
    private readonly Action _execute;

    // Define una función opcional que decide si el botón está habilitado o desactivado.
    private readonly Func<bool>? _canExecute;

    // El constructor recibe la acción y comprueba si la puede ejecutar o no
    public SimpleCommand(Action execute, Func<bool>? canExecute = null){
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    // Ejecuta la condición guardada. Si no hay condición, devuelve true
    public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

    // Llama a la función principal para ejecutar la lógica del comando.
    public void Execute(object? parameter) => _execute();

    // Evento obligatorio de la interfaz que avisa a la UI cuando debe volver a comprobar si el botón debe estar habilitado.
    public event EventHandler? CanExecuteChanged;

    // Método manual para forzar a la interfaz de usuario a que refresque el estado de "habilitado/deshabilitado" del botón.
    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}