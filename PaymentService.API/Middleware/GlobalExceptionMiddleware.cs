using PaymentService.Domain.Exceptions;
using System.Text.Json;

namespace PaymentService.API.Middleware;

/// <summary>
/// 📌 GLOBAL EXCEPTION HANDLER
/// DRY: Her Controller'da try/catch yazmak yerine tek yer
/// </summary>
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
      
    public GlobalExceptionMiddleware(
        RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    { _next = next; _logger = logger; }

    public async Task InvokeAsync(HttpContext context)
    {
        try { await _next(context); }
        catch (DomainException ex)
        { await Write(context, 400, ex.Message); }
        catch (NotFoundException ex)
        { await Write(context, 404, ex.Message); }
        catch (PaymentFraudException ex)
        { await Write(context, 422, ex.Message); }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Beklenmedik hata");
            await Write(context, 500, "Sunucu hatası");
        }
    }

    private static Task Write(HttpContext ctx, int code, string msg)
    {
        ctx.Response.StatusCode = code;
        ctx.Response.ContentType = "application/json";
        return ctx.Response.WriteAsync(
            JsonSerializer.Serialize(new { error = msg, code }));
    }

}
