using TravelMS.Application.CoreService.DTOs.AuthDto;
using TravelMS.Application.CoreService.DTOs.GeneralDto.TravelMS.Application.CoreService.DTOs;

namespace TravelMS.Application.CoreService.Interfaces.IServices
{
    public interface IOAuthService
    {
        // Returns the Google OAuth redirect URL
        string GetGoogleAuthUrl();

        // Handles the callback, exchanges code, returns your JWT
        Task<GeneralResponseDto<AuthResponseDto>> GoogleCallbackAsync(string code);
    }
}