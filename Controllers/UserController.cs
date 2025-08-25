using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TODOAPI.Data;
using TODOAPI.Models;
using TODOAPI.Services;

namespace TODOAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        #region confi
        private readonly UserRepository _userRepository;
        private readonly JwtTokenService _jwtTokenService;

        public UserController(UserRepository userRepository, JwtTokenService jwtTokenService)
        {
            _userRepository = userRepository;
            _jwtTokenService = jwtTokenService;
        }
        #endregion

        #region getall
        [Authorize]
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var users = _userRepository.SelectAll();
            return Ok(users);
        }
        #endregion

        #region getbyid
        [Authorize]
        [HttpGet("{id}")]
        public IActionResult GetUserByID(int id)
        {
            var user = _userRepository.SelectByPK(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }
        #endregion

        #region insert
        [Authorize]
        [HttpPost]
        public IActionResult InsertUser([FromBody] UserModel userModel)
        {
            if (userModel == null)
            {
                return BadRequest();
            }
            bool IsInserted = _userRepository.Insert(userModel);
            if (IsInserted)
            {
                return Ok(new { message = "User Insterted Successfully" });
            }
            return StatusCode(500, "An Error Occurred while Instert The User");
        }
        #endregion

        #region update
        [Authorize]
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] UserModel userModel)
        {
            if (userModel == null || id != userModel.UserID)
            {
                return BadRequest();
            }
            var IsUpdated = _userRepository.Update(userModel);
            if (!IsUpdated)
            {
                return NotFound();
            }
            return NoContent();
        }
        #endregion

        #region delete
        [Authorize(Policy = "AdminOnly")]
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var isDelete = _userRepository.Delete(id);
            if (!isDelete)
            {
                return NotFound();
            }
            return NoContent();
        }
        #endregion

        //[Authorize]
        //[HttpPost("login")]
        //public IActionResult Login([FromBody] UserLoginModel loginModel)
        //{
        //    if (loginModel == null)
        //    {
        //        return BadRequest();
        //    }
        //    var user = _userRepository.Login(loginModel.UserName, loginModel.Password);
        //    if (user == null)
        //    {
        //        return Unauthorized(new { message = "Invalid username or password." });
        //    }
        //    return Ok(user);
        //}

        #region login
        [HttpPost("login")]
        public IActionResult Login([FromBody] UserLoginModel loginModel)
        {
            if (loginModel == null)
            {
                return BadRequest(new { message = "Invalid request." });
            }

            var user = _userRepository.Login(loginModel.UserName, loginModel.Password);
            if (user == null)
            {
                return Unauthorized(new { message = "Invalid username or password." });
            }

            var token = _jwtTokenService.GenerateToken(user);

            return Ok(new
            {
                token,
                user = new
                {
                    user.UserID,
                    user.UserName,
                    user.Email,
                    user.MobileNo,
                    user.Role
                }
            });
        }
        #endregion

        #region register
        //[Authorize]
        [HttpPost("register")]
        public IActionResult Register([FromBody] UserRegisterModel registerModel)
        {
            if (registerModel == null)
            {
                return BadRequest();
            }
            var isRegistered = _userRepository.Register(registerModel);
            if (!isRegistered)
            {
                return StatusCode(500, "An error occurred while registering the user.");
            }
            return Ok(new { message = "User registered successfully." });
        }
        #endregion
    }
}
