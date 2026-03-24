using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelMS.Domain.CoreEntities;

namespace TravelMS.Application.CoreService.Interfaces.IRepositories
{
    public interface IRefreshTokenRepository
    {
        Task CreateAsync(RefreshTokens token);

        Task<Guid> ValidateAndRevokeAsync(string refreshToken);

        Task LogoutAsync(string refreshToken);
    }


}
