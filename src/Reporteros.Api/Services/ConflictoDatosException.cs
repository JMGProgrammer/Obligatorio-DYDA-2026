namespace Reporteros.Api.Services;

public sealed class ConflictoDatosException(string mensaje) : InvalidOperationException(mensaje);
