using System.Security.Claims;
using FreelanceAze_Backend.Application.Common;
using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Auth;
using FreelanceAze_Backend.Application.Interfaces.Services.Auth;
using FreelanceAze_Backend.Api.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [AuditTrail("Autentifikasiya", "qeydiyyat", "Yeni istifadəçi qeydiyyatdan keçdi.", FailureMessage = "Qeydiyyat cəhdi uğursuz oldu.")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
    {
        try
        {
            var result = await _authService.RegisterAsync(request);
            ClearAuthCookies();
            return Ok(ApiResponse<AuthResponseDto>.Succeed(result, "Register successful."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [AuditTrail("Autentifikasiya", "giriş", "İstifadəçi sistemə daxil oldu.", FailureMessage = "Sistemə giriş cəhdi uğursuz oldu.")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        try
        {
            var result = await _authService.LoginAsync(request);
            WriteAuthCookies(result);
            return Ok(ApiResponse<AuthResponseDto>.Succeed(result, "Login successful."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    [AuditTrail("Autentifikasiya", "şifrə bərpa sorğusu", "Şifrə bərpa sorğusu göndərildi.", FailureMessage = "Şifrə bərpa sorğusunu göndərmək mümkün olmadı.")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto request)
    {
        try
        {
            var result = await _authService.ForgotPasswordAsync(request);
            return Ok(ApiResponse<ForgotPasswordResponseDto>.Succeed(result, result.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    [AuditTrail("Autentifikasiya", "şifrə yenilənməsi", "İstifadəçi şifrəsini yenilədi.", FailureMessage = "Şifrəni yeniləmək mümkün olmadı.")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto request)
    {
        try
        {
            var result = await _authService.ResetPasswordAsync(request);
            return Ok(ApiResponse<ResetPasswordResponseDto>.Succeed(result, result.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }

    [HttpPost("refresh-token")]
    [AllowAnonymous]
    [AuditTrail("Autentifikasiya", "token yenilənməsi", "Sessiya tokeni yeniləndi.", FailureMessage = "Sessiya tokenini yeniləmək mümkün olmadı.")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
    {
        try
        {
            var normalizedRequest = new RefreshTokenRequestDto
            {
                AccessToken = string.IsNullOrWhiteSpace(request.AccessToken)
                    ? Request.Cookies[AuthCookieNames.AccessToken] ?? string.Empty
                    : request.AccessToken,
                RefreshToken = string.IsNullOrWhiteSpace(request.RefreshToken)
                    ? Request.Cookies[AuthCookieNames.RefreshToken] ?? string.Empty
                    : request.RefreshToken
            };

            var result = await _authService.RefreshTokenAsync(normalizedRequest);
            WriteAuthCookies(result);
            return Ok(ApiResponse<AuthResponseDto>.Succeed(result, "Token refreshed."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }

    [HttpPost("logout")]
    [Authorize]
    [AuditTrail("Autentifikasiya", "çıxış", "İstifadəçi sistemdən çıxış etdi.", FailureMessage = "Sistemdən çıxış əməliyyatı uğursuz oldu.")]
    public async Task<IActionResult> Logout([FromBody] LogoutRequestDto request)
    {
        try
        {
            request.RefreshToken = string.IsNullOrWhiteSpace(request.RefreshToken)
                ? Request.Cookies[AuthCookieNames.RefreshToken] ?? string.Empty
                : request.RefreshToken;

            await _authService.LogoutAsync(request);
            ClearAuthCookies();
            return Ok(ApiResponse<string>.Succeed("Logged out successfully."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }

    [HttpGet("me")]
    [Authorize]
    [AuditTrail("Autentifikasiya", "cari sessiyanın oxunması", "Cari istifadəçi sessiyası oxundu.", FailureMessage = "Cari istifadəçi sessiyasını oxumaq mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> Me()
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiResponse<string>.Fail("Unauthorized"));

            var result = await _authService.GetCurrentUserAsync(userId);
            return Ok(ApiResponse<UserSessionDto>.Succeed(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }

    private void WriteAuthCookies(AuthResponseDto response)
    {
        var accessTokenOptions = BuildCookieOptions(response.AccessTokenExpiresAt);
        var refreshTokenOptions = BuildCookieOptions(response.RefreshTokenExpiresAt);

        Response.Cookies.Append(AuthCookieNames.AccessToken, response.AccessToken, accessTokenOptions);
        Response.Cookies.Append(AuthCookieNames.RefreshToken, response.RefreshToken, refreshTokenOptions);
    }

    private void ClearAuthCookies()
    {
        Response.Cookies.Delete(AuthCookieNames.AccessToken, BuildCookieOptions(DateTime.UtcNow.AddDays(-1)));
        Response.Cookies.Delete(AuthCookieNames.RefreshToken, BuildCookieOptions(DateTime.UtcNow.AddDays(-1)));
    }

    private CookieOptions BuildCookieOptions(DateTime expiresAt)
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            IsEssential = true,
            Path = "/",
            Expires = new DateTimeOffset(expiresAt)
        };
    }
}
