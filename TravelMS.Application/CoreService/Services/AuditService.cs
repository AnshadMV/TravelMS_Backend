using TravelMS.Application.CoreService.DTOs.AuditDto;
using TravelMS.Application.CoreService.Interfaces.IRepositories;
using TravelMS.Application.CoreService.Interfaces.IServices;
using TravelMS.Application.CoreService.Interfaces.IServices;

namespace TravelMS.Application.CoreService.Services
{
    public class AuditService(IAuditRepository repository) : IAuditService
    {
        private readonly IAuditRepository _repository = repository;

        public async Task LogAsync(WriteAuditLogDto dto)
        {
            // Fire and forget — audit failure must never break main flow
            try
            {
                await _repository.WriteGlobalAuditAsync(dto);
            }
            catch
            {
                // Silently swallow — logging should never crash the app
            }
        }

        public async Task LogLoginAsync(WriteLoginAuditDto dto)
        {
            try
            {
                await _repository.WriteLoginAuditAsync(dto);
            }
            catch
            {
                // Silently swallow
            }
        }
    }
}