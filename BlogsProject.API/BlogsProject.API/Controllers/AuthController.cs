using BlogsProject.API.Models.Domain;
using BlogsProject.API.Models.Dto;
using BlogsProject.API.Repository;
using BlogsProject.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlogsProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly PasswordHasher _passwordHasher;
        private readonly JwtTokenService _jwtTokenService;

        public AuthController(IUserRepository userRepository, IRoleRepository roleRepository,
                                 PasswordHasher passwordHasher, JwtTokenService jwtTokenService)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenService = jwtTokenService;
        }

        // ✅ Register API
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            // Check if username already exists
            var existingUser = await _userRepository.GetUserByUsernameOrEmail(dto.Username);
            if (existingUser != null)
                return BadRequest("Username already exists.");

            // Check if email already exists
            var existingEmail = await _userRepository.GetUserByUsernameOrEmail(dto.Email);
            if (existingEmail != null)
                return BadRequest("Email already exists.");

          
            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = _passwordHasher.HashPassword(dto.Password)
            };

            // ✅ Insert user and get the new UserId
            var userId = await _userRepository.Register(user);
            user.Id = userId; // ✅ Important: set the generated Id

            // Get role
            var role = await _roleRepository.GetRoleByName(dto.Role);
            if (role == null)
                return BadRequest("Role does not exist.");

            // ✅ Assign role to the new user
            await _roleRepository.AssignRoleToUser(user.Id, role.Id);

            return Ok("User registered successfully.");
        }


        // ✅ Login API
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userRepository.GetUserByUsernameOrEmail(dto.UsernameOrEmail);
            if (user == null || !_passwordHasher.VerifyPassword(dto.Password, user.PasswordHash))
                return Unauthorized("Invalid username/email or password.");

            var roles = await _roleRepository.GetUserRoles(user.Id);
            var token = _jwtTokenService.GenerateToken(user, roles);

            return Ok(new
            {
                Token = token,
                UserDetails = new
                {
                    user.Id,
                    user.Username,
                    user.Email,
                    Roles = roles
                }
            });
        }

        // ✅ Example of Role-Protected API
        [Authorize(Roles = "Admin")]
        [HttpGet("admin-area")]
        public IActionResult AdminArea()
        {
            return Ok("You are in the Admin area.");
        }
    }
}
