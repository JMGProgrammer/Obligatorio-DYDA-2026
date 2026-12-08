using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Reporteros.Api.Services;

namespace Reporteros.Api.Controllers;

internal sealed class ErroresApiHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception error, CancellationToken cancellationToken)
    {
        var (codigo, detalle) = error switch
        {
            ArgumentException => (400, error.Message),
            UnauthorizedAccessException => (403, "No tenés permiso para realizar esta operación."),
            KeyNotFoundException => (404, error.Message),
            ConflictoDatosException => (409, error.Message),
            DbUpdateConcurrencyException => (409, "El registro cambió. Volvé a cargarlo antes de guardar."),
            DbUpdateException { InnerException: MySqlConnector.MySqlException { Number: 1062 or 1451 or 1452 } } =>
                (409, "El registro está duplicado o tiene vínculos que impiden este cambio."),
            _ => (500, "Ocurrió un error al procesar la solicitud.")
        };
        await Results.Problem(detail: detalle, statusCode: codigo).ExecuteAsync(contexto);
        return true;
    }
}
