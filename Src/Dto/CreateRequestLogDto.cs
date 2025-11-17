using System.Net;

namespace Api.Src.Dto;


public class CreateRequestLogDto
{
    public required string Method { get; init;}

    public required DateTime RequestStartDate { get;set;}

    public required string PathAndQuery { get;init;}

    public required string? IPAddress  {get;init;}

    public required string? UserAgent { get;init;}

    public required int  HttpResponseCode { get;init;}

    public required TimeSpan? LoadTime {get;init;}
}