using BCrypt.Net;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Mvc;
using test_app.Common;
using test_app.DTOs.Auth;
using test_app.DTOs.User;
using test_app.Models;
using test_app.Services;

namespace test_app.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly TokenService _tokenService;

        public AuthController(UserService userService, TokenService tokenService)
        {
            _userService = userService;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<ApiResponse<AuthResponseDto>> Register(RegisterDto request)
        {
            ApiResponse<AuthResponseDto> res = new();

            var existingUser = await _userService.GetByEmailAsync(request.Email);
            if (existingUser != null)
            {
                res.Status = false;
                res.Message = "User already exists.";
                return res;
            }

            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                TwoFactorEnabled = request.TwoFactorEnabled,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _userService.CreateAsync(user);

            var token = _tokenService.GenerateToken(user);

            res.Status = true;
            res.Result = new AuthResponseDto
            {
                Token = token,
                User = new UserDto
                {
                    Id = user.Id!,
                    Name = user.Name,
                    Email = user.Email
                }
            };
            res.Message = "Account created successfully";

            return res;
        }

        [HttpPost("google-signup")]
        public async Task<ApiResponse<AuthResponseDto>> GoogleAuth([FromBody] GoogleLoginRequest request)
        {
            var response = new ApiResponse<AuthResponseDto>();

            try
            {
                var settings = new GoogleJsonWebSignature.ValidationSettings()
                {
                    Audience = new[] { Environment.GetEnvironmentVariable("GOOGLE_CLIENT_ID") }
                };

                var payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken, settings);

                var email = payload.Email;
                var name = payload.Name;

                // 🔍 Check user
                var user = await _userService.GetByEmailAsync(email);

                bool isNewUser = false;

                if (user == null)
                {
                    // 🆕 SIGNUP
                    user = new User
                    {
                        Email = email,
                        Name = name,
                        Provider = "Google",
                        GoogleId = payload.Subject
                    };

                    await _userService.CreateAsync(user);
                    isNewUser = true;
                }
                else
                {
                    // 🔗 Link Google if existing local user
                    if (user.Provider == "Local")
                    {
                        var updateDto = new UpdateProfileDto
                        {
                            Name = user.Name,
                            Email = user.Email,
                            Provider = "Google",
                            GoogleId = payload.Subject
                        };

                        await _userService.UpdateAsync(user.Id, updateDto);
                    }
                }

                // 🔐 Generate JWT
                var token = _tokenService.GenerateToken(user);

                response.Status = true;
                response.Message = isNewUser ? "Google Signup Successful" : "Google Login Successful";
                response.Result = new AuthResponseDto
                {
                    Token = token,
                    User = new UserDto
                    {
                        Id = user.Id!,
                        Name = user.Name,
                        Email = user.Email
                    }
                };

                return response;
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = "Google authentication failed";
                response.Result = null;

                return response;
            }
        }

        [HttpPost("login")]
        public async Task<ApiResponse<AuthResponseDto>> Login(LoginDto request)
        {
            ApiResponse<AuthResponseDto> res = new();

            var user = await _userService.GetByEmailAsync(request.Email);

            if(user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
            {
                res.Status = false;
                res.Message = "Invalid email or password";
                return res;
            }

            if (user.TwoFactorEnabled)
            {
                var otp = new Random().Next(100000, 999999).ToString();

                user.OtpCode = otp;
                user.UpdatedAt = DateTime.UtcNow;

                await _userService.UpdateOtpAsync(user.Id!, otp);

                res.Status = true;
                res.Message = "Otp sent successfully.";
                return res;
            }

            var token = _tokenService.GenerateToken(user);

            res.Status = true;
            res.Result = new AuthResponseDto
            {
                Token = "Bearer " + token,
                User = new UserDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email
                }
            };
            res.Message = "Login successful";

            return res;
        }

        [HttpPost("verify-otp")]
        public async Task<ApiResponse<AuthResponseDto>> VerifyOtp(VerifyOtpDto request)
        {
            ApiResponse<AuthResponseDto> res = new();
            var user = await _userService.GetByEmailAsync(request.Email);

            if(user == null || user.OtpCode != request.Otp)
            {
                res.Status = false;
                res.Message = "Invalid OTP";
                return res;
            }

            await _userService.ClearOtpAsync(user.Id!);

            var token = _tokenService.GenerateToken(user);

            res.Status = true;
            res.Result = new AuthResponseDto
            {
                Token = "Bearer " + token,
                User = new UserDto
                {
                    Id = user.Id!,
                    Name = user.Name,
                    Email = user.Email
                }
            };
            res.Message = "Login successful";

            return res;
        }

        [HttpPost("resend-otp")]
        public async Task<ApiResponse<AuthResponseDto>> ResendOtp(ResendOtpDto request)
        {
            ApiResponse<AuthResponseDto> res = new();
            var user = await _userService.GetByEmailAsync(request.Email);
            await _userService.ClearOtpAsync(user.Id!);

            var otp = new Random().Next(100000, 999999).ToString();

            user.OtpCode = otp;
            user.UpdatedAt = DateTime.UtcNow;

            await _userService.UpdateOtpAsync(user.Id!, otp);

            res.Status = true;
            res.Message = "Otp sent successfully.";
            return res;
        }
    }
}
