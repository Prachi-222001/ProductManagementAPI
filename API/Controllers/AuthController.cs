using Application.DTOs;
using Application.Interfaces;
using Asp.Versioning;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Domain.Entities;

namespace API.Controllers
{
    /// <summary>
    /// Provides authentication endpoints for user login, token refresh, and logout.
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IRefreshTokenRepository _refreshTokenRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthController"/> class.
        /// </summary>
        /// <param name="jwtTokenGenerator">Service used to generate JWT access tokens.</param>
        /// <param name="refreshTokenRepository">Repository used to manage refresh tokens.</param>
        public AuthController(
            IJwtTokenGenerator jwtTokenGenerator,
            IRefreshTokenRepository refreshTokenRepository)
        {
            _jwtTokenGenerator = jwtTokenGenerator;
            _refreshTokenRepository = refreshTokenRepository;
        }

        /// <summary>
        /// Authenticates the user and generates an access token and refresh token.
        /// </summary>
        /// <param name="request">User login credentials.</param>
        /// <returns>JWT access token and refresh token.</returns>
        /// <response code="200">Login successful.</response>
        /// <response code="401">Invalid username or password.</response>
        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            if (request.Username != "admin" || request.Password != "admin123")
            {
                return Unauthorized("Invalid Username or Password");
            }

            var accessToken = _jwtTokenGenerator.GenerateToken(request.Username);

            var refreshToken = Guid.NewGuid().ToString();

            var refreshTokenEntity = new RefreshToken
            {
                Token = refreshToken,
                Username = request.Username,
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };

            await _refreshTokenRepository.AddAsync(refreshTokenEntity);
            await _refreshTokenRepository.SaveChangesAsync();

            return Ok(new ApiResponse<LoginResponseDto>
            {
                Success = true,
                Message = "Login successful.",
                Data = new LoginResponseDto
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken
                }
            });
        }

        /// <summary>
        /// Generates a new access token using a valid refresh token.
        /// </summary>
        /// <param name="request">Refresh token request.</param>
        /// <returns>New access token and refresh token.</returns>
        /// <response code="200">Token refreshed successfully.</response>
        /// <response code="401">Invalid or expired refresh token.</response>
        [AllowAnonymous]
        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken(RefreshTokenRequestDto request)
        {
            var token = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken);

            if (token == null || token.IsRevoked || token.ExpiryDate <= DateTime.UtcNow)
            {
                return Unauthorized("Invalid Refresh Token");
            }

            var accessToken = _jwtTokenGenerator.GenerateToken(token.Username);

            return Ok(new ApiResponse<LoginResponseDto>
            {
                Success = true,
                Message = "Token refreshed successfully.",
                Data = new LoginResponseDto
                {
                    AccessToken = accessToken,
                    RefreshToken = token.Token
                }
            });
        }

        /// <summary>
        /// Logs out the authenticated user by revoking the refresh token.
        /// </summary>
        /// <param name="request">Refresh token to be revoked.</param>
        /// <returns>Logout confirmation.</returns>
        /// <response code="200">Logout successful.</response>
        /// <response code="404">Refresh token not found.</response>
        [Authorize]
        [HttpPost("Logout")]
        public async Task<IActionResult> Logout(RefreshTokenRequestDto request)
        {
            var token = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken);

            if (token == null)
            {
                return NotFound("Refresh Token not found.");
            }

            token.IsRevoked = true;

            await _refreshTokenRepository.SaveChangesAsync();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Logged out successfully."
            });
        }
    }
}