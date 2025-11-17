using System.Diagnostics;
using Api.Src.Dto;
using Api.Src.Interfaces;
using Microsoft.AspNetCore.Http.Extensions;

namespace Api.Src.Middleware;

public class RequestLoggingMiddleware(
    IServiceScopeFactory serviceScopeFactory,
    RequestDelegate next)
{
    private const string ResponseTimer = "ResponseTimer";
    private readonly RequestDelegate _next = next;

    public async Task Invoke(HttpContext httpContext)
    {
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        httpContext.Items.TryAdd(ResponseTimer, stopwatch);
        var requestStartDate = DateTime.UtcNow;
   

        httpContext.Response.OnCompleted(async () =>
        {
            using var scope = serviceScopeFactory.CreateScope();

            IRequestLoggingService requestLoggingService = scope.ServiceProvider.GetRequiredService<IRequestLoggingService>();

            Stopwatch? responseTimer = null;
            if (httpContext.Items.TryGetValue(ResponseTimer, out var timer))
            {
                responseTimer = timer as Stopwatch;
                responseTimer?.Stop();
            }
            CreateRequestLogDto createRequestLogDto = new()
            {
                RequestStartDate = requestStartDate,
                HttpResponseCode = httpContext.Response.StatusCode,
                IPAddress = httpContext.Connection.RemoteIpAddress?.ToString(),
                LoadTime = stopwatch?.Elapsed,
                Method = httpContext.Request.Method,
                UserAgent = httpContext.Request.Headers.UserAgent,
                PathAndQuery = httpContext.Request.GetEncodedPathAndQuery()

            };
            requestLoggingService.Create(createRequestLogDto);
        });

        await _next(httpContext);

    }

}

