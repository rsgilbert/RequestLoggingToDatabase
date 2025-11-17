using Api.Src.Dto;

namespace Api.Src.Interfaces;


public interface IRequestLoggingService
{
    void Create(CreateRequestLogDto createRequestLogDto);
}