using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelMS.Application.CoreService.DTOs.AuthDto;
using TravelMS.Application.CoreService.DTOs.GeneralDto.TravelMS.Application.CoreService.DTOs;
using TravelMS.Application.CoreService.DTOs.TenantDto;
using TravelMS.Application.CoreService.Interfaces.IServices;

namespace TravelMS.WebAPI.Controllers.CoreService
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(IAuthService service, IOAuthService oauthService) : ControllerBase
    {
        private readonly IAuthService _service = service;
        private readonly IOAuthService _oauthService = oauthService;



        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var response = await _service.LoginAsync(request);
            if (response.StatusCode == 200 && response.Data != null)
            {
                SetTokenCookies(response.Data.AccessToken, response.Data.RefreshToken);
                return Ok(new GeneralResponseDto<object>
                {
                    StatusCode = 200,
                    Message = response.Message
                });
            }

            return StatusCode(response.StatusCode, new GeneralResponseDto<object>
            {
                StatusCode = response.StatusCode,
                Message = response.Message
            });
        }
       
        
        
        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh()
        {
            // Read refresh token from cookie, NOT from body
            var refreshToken = Request.Cookies["refreshToken"];
            if (string.IsNullOrEmpty(refreshToken))
                return StatusCode(401, GeneralResponseDto<object>.Failure(401, "No refresh token found"));

            var response = await _service.RefreshAsync(refreshToken);

            if (response.StatusCode == 200 && response.Data != null)
            {
                SetTokenCookies(response.Data.AccessToken, response.Data.RefreshToken);
                return Ok(new GeneralResponseDto<object>
                {
                    StatusCode = 200,
                    Message = response.Message
                });
            }

            return StatusCode(response.StatusCode, new GeneralResponseDto<object>
            {
                StatusCode = response.StatusCode,
                Message = response.Message
            });
        }

       
        
        
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            // Read refresh token from cookie
            var refreshToken = Request.Cookies["refreshToken"];
            if (string.IsNullOrEmpty(refreshToken))
                return StatusCode(400, GeneralResponseDto<object>.Failure(400, "No refresh token cookie found"));

            var response = await _service.LogoutAsync(refreshToken);

            // Clear both cookies on logout
            ClearTokenCookies();

            return StatusCode(response.StatusCode, new GeneralResponseDto<object>
            {
                StatusCode = response.StatusCode,
                Message = response.Message
            });
        }




        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var userId = Guid.Parse(User.FindFirst("userId")!.Value);
            var tenantClaim = User.FindFirst("tenantId")?.Value;

            Guid? tenantId = string.IsNullOrEmpty(tenantClaim)
                ? null
                : Guid.Parse(tenantClaim);

            var response = await _service.GetMeAsync(userId, tenantId);

            return StatusCode(response.StatusCode, response);
        }
      
        
        [HttpGet("oauth/google")]
        [AllowAnonymous]
        public IActionResult GoogleLogin()
        {
            var url = _oauthService.GetGoogleAuthUrl();
            return Ok(new { redirectUrl = url });
        }



        [HttpGet("oauth/google/callback")]
        [AllowAnonymous]
        public async Task<IActionResult> GoogleCallback([FromQuery] string code)
        {
            if (string.IsNullOrEmpty(code))
                return BadRequest(new { message = "Authorization code is missing" });

            var result = await _oauthService.GoogleCallbackAsync(code);

            if (result.StatusCode == 200 && result.Data != null)
            {
                SetTokenCookies(result.Data.AccessToken, result.Data.RefreshToken);
                return Ok(new GeneralResponseDto<object>
                {
                    StatusCode = 200,
                    Message = result.Message
                });
            }

            return StatusCode(result.StatusCode, new GeneralResponseDto<object>
            {
                StatusCode = result.StatusCode,
                Message = result.Message
            });
        }





        private void SetTokenCookies(string accessToken, string refreshToken)
        {
            var accessOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,               // HTTPS only
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddMinutes(2)  // match JWT expiry
            };

            var refreshOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(14)     // match refresh token expiry
                                                                // Optional: Path = "/api/auth/refresh"         // restrict refresh cookie path
            };

            Response.Cookies.Append("accessToken", accessToken, accessOptions);
            Response.Cookies.Append("refreshToken", refreshToken, refreshOptions);
        }

        private void ClearTokenCookies()
        {
            Response.Cookies.Delete("accessToken");
            Response.Cookies.Delete("refreshToken");
        }

    }

}
