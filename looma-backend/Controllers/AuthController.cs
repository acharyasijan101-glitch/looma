using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoomaBackend.DTOs;
using LoomaBackend.Models;
using LoomaBackend.Services;
using LoomaBackend.Data;

namespace LoomaBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly IImpersonationService _impersonationService;
        private readonly ApplicationDbContext _context;

        public AuthController(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            ITokenService tokenService,
            IImpersonationService impersonationService,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _impersonationService = impersonationService;
            _context = context;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDTO>> Register(RegisterDTO registerDto)
        {
            if (await _userManager.FindByEmailAsync(registerDto.Email) != null)
            {
                return BadRequest(new { message = "Email already exists" });
            }

            var user = new User
            {
                UserName = registerDto.Email,
                Email = registerDto.Email,
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                IsArtisan = registerDto.IsArtisan,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded)
            {
                return BadRequest(new { message = "Registration failed", errors = result.Errors });
            }

            var token = _tokenService.CreateToken(user);

            return Ok(new AuthResponseDTO
            {
                Token = token,
                Email = user.Email!,
                UserId = user.Id,
                FirstName = user.FirstName!,
                LastName = user.LastName!,
                IsArtisan = user.IsArtisan,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            });
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDTO>> Login(LoginDTO loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);

            if (user == null)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);

            if (!result.Succeeded)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }

            user.LastLoginAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            // Get user roles
            var userRoles = await _context.UserRoles
                .Include(ur => ur.Role)
                .Where(ur => ur.UserId == user.Id)
                .Select(ur => ur.Role.Name)
                .ToListAsync();

            var token = _tokenService.CreateToken(user);

            return Ok(new AuthResponseDTO
            {
                Token = token,
                Email = user.Email!,
                UserId = user.Id,
                FirstName = user.FirstName!,
                LastName = user.LastName!,
                IsArtisan = user.IsArtisan,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                Roles = userRoles
            });
        }

        [HttpGet("validate")]
        public ActionResult ValidateToken()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return Ok(new { valid = true, userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value });
            }

            return Unauthorized(new { valid = false });
        }

        [HttpPost("impersonate/{userId}")]
        public async Task<ActionResult<AuthResponseDTO>> Impersonate(string userId)
        {
            // Get current user
            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized(new { message = "Not authenticated" });
            }

            var currentUser = await _userManager.FindByIdAsync(currentUserId);
            if (currentUser == null)
            {
                return Unauthorized(new { message = "Current user not found" });
            }

            // Check hierarchical impersonation permission
            var canImpersonate = await _impersonationService.CanImpersonate(currentUserId, userId);
            if (!canImpersonate)
            {
                return StatusCode(403, new { message = "You do not have permission to impersonate this user. Only higher-level admins can impersonate lower-level users." });
            }

            // Get target user to impersonate
            var targetUser = await _userManager.FindByIdAsync(userId);
            if (targetUser == null)
            {
                return NotFound(new { message = "Target user not found" });
            }

            // Create token for target user with impersonation claim
            var token = _tokenService.CreateImpersonationToken(targetUser, currentUserId);

            return Ok(new AuthResponseDTO
            {
                Token = token,
                Email = targetUser.Email!,
                UserId = targetUser.Id,
                FirstName = targetUser.FirstName!,
                LastName = targetUser.LastName!,
                IsArtisan = targetUser.IsArtisan,
                ExpiresAt = DateTime.UtcNow.AddHours(2), // Shorter expiry for impersonation
                IsImpersonating = true,
                ImpersonatorId = currentUserId
            });
        }

        [HttpGet("impersonatable-users")]
        public async Task<ActionResult> GetImpersonatableUsers()
        {
            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized(new { message = "Not authenticated" });
            }

            var userIds = await _impersonationService.GetImpersonatableUserIds(currentUserId);
            
            var users = await _userManager.Users
                .Where(u => userIds.Contains(u.Id))
                .Select(u => new
                {
                    u.Id,
                    u.Email,
                    u.FirstName,
                    u.LastName,
                    u.IsArtisan
                })
                .ToListAsync();

            return Ok(users);
        }

        [HttpPost("stop-impersonation")]
        public async Task<ActionResult<AuthResponseDTO>> StopImpersonation()
        {
            // Get impersonator ID from claims
            var impersonatorId = User.FindFirst("ImpersonatorId")?.Value;
            if (string.IsNullOrEmpty(impersonatorId))
            {
                return BadRequest(new { message = "Not currently impersonating" });
            }

            var originalUser = await _userManager.FindByIdAsync(impersonatorId);
            if (originalUser == null)
            {
                return NotFound(new { message = "Original user not found" });
            }

            // Create normal token for original user
            var token = _tokenService.CreateToken(originalUser);

            return Ok(new AuthResponseDTO
            {
                Token = token,
                Email = originalUser.Email!,
                UserId = originalUser.Id,
                FirstName = originalUser.FirstName!,
                LastName = originalUser.LastName!,
                IsArtisan = originalUser.IsArtisan,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsImpersonating = false
            });
        }
    }
}
