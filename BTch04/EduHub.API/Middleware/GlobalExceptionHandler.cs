using EduHub.Application.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Middleware;

// Xử lý lỗi toàn cục: mọi exception chưa bắt đều đi qua đây và trở thành ProblemDetails (RFC 9457).
public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment env) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        var (status, title) = ex switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Không tìm thấy"),
            ConflictException => (StatusCodes.Status409Conflict, "Xung đột dữ liệu"),
            BusinessRuleException => (StatusCodes.Status400BadRequest, "Vi phạm luật nghiệp vụ"),
            _ => (StatusCodes.Status500InternalServerError, "Lỗi máy chủ")
        };

        var isServerError = status == StatusCodes.Status500InternalServerError;
        if (isServerError)
            logger.LogError(ex, "Lỗi chưa xử lý tại {Path}", ctx.Request.Path.Value);
        else
            logger.LogWarning("Lỗi nghiệp vụ {StatusCode} tại {Path}: {Message}",
                status, ctx.Request.Path.Value, ex.Message);

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = isServerError && !env.IsDevelopment() ? "Đã có lỗi xảy ra, vui lòng thử lại sau." : ex.Message,
            Instance = ctx.Request.Path
        };
        problem.Extensions["traceId"] = ctx.TraceIdentifier;

        ctx.Response.StatusCode = status;
        await ctx.Response.WriteAsJsonAsync(problem, options: null,
            contentType: "application/problem+json", cancellationToken: ct);
        return true;
    }
}
