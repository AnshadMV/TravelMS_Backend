using TravelMS.Application.CoreService.DTOs.AuthDto;

namespace TravelMS.Application.CoreService.Interfaces.IServices
{
    // Abstracts the Google HTTP calls — keeps OAuthService testable
    public interface IGoogleAuthProvider
    {
        Task<string> ExchangeCodeForAccessTokenAsync(string code);
        Task<GoogleUserInfoDto> GetUserInfoAsync(string accessToken);
    }
}