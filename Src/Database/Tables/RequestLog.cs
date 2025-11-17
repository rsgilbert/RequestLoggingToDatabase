namespace Api.Src.Tables;


public class RequestLog
{
    public int Id { get;set;}

    public DateTime RequestStartDate { get;set;}

    public required string Method { get;set;} 

    public required int HttpResponseCode {get;set;}

    public required string PathAndQuery { get;set; }

    public string? IPAddress { get;set;}

    public string? UserAgent { get;set;}

    public TimeSpan? LoadTime { get;set;}
}