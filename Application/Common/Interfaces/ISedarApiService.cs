using Application.Features.SedarSync.DTOs;

namespace Application.Common.Interfaces
{
    public interface ISedarApiService
    {
        Task<SedarDTO> SyncAll();
    }
}
