using TravelMS.Application.CoreService.Interfaces.IRepositories;

using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelMS.Infrastructure.CoreService.Dapper;
using TravelMS.Domain.CoreEntities;

namespace TravelMS.Infrastructure.CoreService.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly DapperContext _context;

        public RefreshTokenRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(RefreshTokens token)
        {
            var sql = @"
INSERT INTO RefreshTokens
(
    Id,
    UserId,
    Token,
    ExpiresOn,
    CreatedOn
)
VALUES
(
    @Id,
    @UserId,
    @Token,
    @ExpiresOn,
    GETUTCDATE()
)";


            using var connection = _context.CreateConnection();

            await connection.ExecuteAsync(sql, new
            {
                token.Id,
                token.UserId,
                token.Token,
                token.ExpiresOn
            });
        }


        public async Task<Guid> ValidateAndRevokeAsync(string refreshToken)
        {
            using var connection = _context.CreateConnection();

            return await connection.QuerySingleAsync<Guid>(
                "sp_RefreshToken",
                new { RefreshToken = refreshToken },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task LogoutAsync(string refreshToken)
        {
            using var connection = _context.CreateConnection();

            await connection.ExecuteAsync(
                "sp_Logout",
                new { RefreshToken = refreshToken },
                commandType: CommandType.StoredProcedure
            );
        }

    }

}
