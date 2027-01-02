using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;

namespace MrAgenticAi.Windows.ViewModels;

/// <summary>
/// Base view model with common functionality
/// </summary>
public abstract partial class BaseViewModel : ObservableObject, IDisposable
{
    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private bool _hasError;

    protected BaseViewModel()
    {
        PropertyChanged += OnPropertyChanged;
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ErrorMessage))
        {
            HasError = !string.IsNullOrEmpty(ErrorMessage);
        }
    }

    protected void SetError(string message)
    {
        ErrorMessage = message;
    }

    protected void ClearError()
    {
        ErrorMessage = null;
    }

    public virtual void Dispose()
    {
        PropertyChanged -= OnPropertyChanged;
    }
}