using TravelMS.Application.CoreService.DTOs.GeneralDto.TravelMS.Application.CoreService.DTOs;
using TravelMS.Application.CoreService.DTOs.OtpDto;

namespace TravelMS.Application.CoreService.Interfaces.IServices
{
    public interface IOtpService
    {
        Task<GeneralResponseDto<SendOtpResponseDto>> SendVerificationOtpAsync(
            Guid userId, Guid tenantId);

        Task<GeneralResponseDto<string>> VerifyEmailOtpAsync(
            Guid userId, Guid tenantId, VerifyOtpDto dto);

        Task<GeneralResponseDto<SendOtpResponseDto>> PlatformSendVerificationOtpAsync(
            Guid tenantId);
    }
}