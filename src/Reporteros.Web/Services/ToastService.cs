using System;

namespace Reporteros.Web.Services;

public sealed class ToastService
{
    public event Action<ToastMessage>? OnShow;

    public void ShowSuccess(string mensaje, string? titulo = null)
        => OnShow?.Invoke(new ToastMessage(titulo ?? "Éxito", mensaje, ToastType.Success));

    public void ShowError(string mensaje, string? titulo = null)
        => OnShow?.Invoke(new ToastMessage(titulo ?? "Error", mensaje, ToastType.Error));

    public void ShowWarning(string mensaje, string? titulo = null)
        => OnShow?.Invoke(new ToastMessage(titulo ?? "Atención", mensaje, ToastType.Warning));

    public void ShowInfo(string mensaje, string? titulo = null)
        => OnShow?.Invoke(new ToastMessage(titulo ?? "Info", mensaje, ToastType.Info));
}

public sealed record ToastMessage(string Titulo, string Mensaje, ToastType Tipo);

public enum ToastType
{
    Success,
    Error,
    Warning,
    Info
}
