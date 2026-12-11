using System.Net;
using System.Text.Json;

namespace BancoAula.API.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

            var resposta = new
            {
                erro = ex.Message,
                status = context.Response.StatusCode
            };

            var json = JsonSerializer.Serialize(resposta);
            await context.Response.WriteAsync(json);
        }
    }
}