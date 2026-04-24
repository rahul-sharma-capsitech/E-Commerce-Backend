using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using test_app.Common;
using test_app.DTOs.User;
using test_app.Services;

namespace test_app.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet("{id}")]
        public async Task<ApiResponse<UserProfileDto>> GetProfile(string id)
        {
            ApiResponse<UserProfileDto> res = new();
            var user = await _userService.GetByIdAsync(id);

            if (user == null)
            {
                res.Status = false;
                res.Message = "User not found.";
                return res;
            }

            var userDto = new UserProfileDto
            {
                UserId = user.Id,
                Name = user.Name,
                Email = user.Email,
                Phone = user.Phone
            };

            res.Status = true;
            res.Result = userDto;
            res.Message = "User data";

            return res;
        } 

        //public async Task<ApiResponse<UpdateProfileDto>> UpdateProfile(string id)
        //{
        //    ApiResponse<UpdateProfileDto> res = new();
        //    var user = await _userService.GetByIdAsync
        //}
    }
}
