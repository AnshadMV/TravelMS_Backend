using TravelMS.Application.CoreService.DTOs.AuthDto;
using TravelMS.Application.CoreService.DTOs.GeneralDto.TravelMS.Application.CoreService.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelMS.Application.CoreService.Interfaces.IServices
{
    public interface IAuthService
    {
        Task<GeneralResponseDto<AuthResponseDto>> LoginAsync(LoginRequestDto request);
        Task<GeneralResponseDto<AuthResponseDto>> RefreshAsync(string refreshToken);
        Task<GeneralResponseDto<string>> LogoutAsync(string refreshToken);
        Task<GeneralResponseDto<MeResponseDto>> GetMeAsync(Guid userId, Guid? tenantId);

    }

}
