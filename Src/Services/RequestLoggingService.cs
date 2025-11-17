using Api.Src.Database;
using Api.Src.Dto;
using Api.Src.Interfaces;
using Api.Src.Tables;

namespace Api.Src.Services;

public class RequestLoggingService(RequestLoggingDbContext requestLoggingDbContext) : IRequestLoggingService
{
    public void Create(CreateRequestLogDto createRequestLogDto)
    {
        var log = new RequestLog
        {
            HttpResponseCode = (int)createRequestLogDto.HttpResponseCode,
            RequestStartDate = createRequestLogDto.RequestStartDate,
            Method = createRequestLogDto.Method,
            PathAndQuery = createRequestLogDto.PathAndQuery,
            IPAddress = createRequestLogDto.IPAddress,
            LoadTime = createRequestLogDto.LoadTime,
            UserAgent = createRequestLogDto.UserAgent
        };
        requestLoggingDbContext.RequestLogs.Add(log);
        requestLoggingDbContext.SaveChanges();
    }
}