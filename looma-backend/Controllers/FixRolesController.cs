using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoomaBackend.Data;
using LoomaBackend.Models;

namespace LoomaBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FixRolesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FixRolesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("assign-producer-roles")]
        public async Task<IActionResult> AssignProducerRoles()
        {
            try
            {
                // Get Artisan Owner role
                var artisanRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Artisan Owner");
                if (artisanRole == null)
                {
                    return BadRequest(new { message = "Artisan Owner role not found" });
                }

                // Get all producer emails
                var producerEmails = new[]
                {
                    "maria.santos@looma.com",
                    "luca.valastro@looma.com",
                    "elena.vasquez@looma.com",
                    "raj.patel@looma.com",
                    "yuki.tanaka@looma.com"
                };

                var assigned = 0;
                var alreadyAssigned = 0;

                foreach (var email in producerEmails)
                {
                    var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
                    if (user == null) continue;

                    // Check if already has role
                    var existingRole = await _context.UserRoles
                        .FirstOrDefaultAsync(ur => ur.UserId == user.Id && ur.RoleId == artisanRole.Id);

                    if (existingRole == null)
                    {
                        // Assign role
                        var userRole = new UserRole
                        {
                            UserId = user.Id,
                            RoleId = artisanRole.Id,
                            AssignedAt = DateTime.UtcNow
                        };
                        _context.UserRoles.Add(userRole);
                        assigned++;
                    }
                    else
                    {
                        alreadyAssigned++;
                    }
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Producer roles fixed successfully",
                    assigned = assigned,
                    alreadyAssigned = alreadyAssigned,
                    total = producerEmails.Length
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error fixing roles", error = ex.Message });
            }
        }

        [HttpGet("check-roles")]
        public async Task<IActionResult> CheckRoles()
        {
            var producerEmails = new[]
            {
                "maria.santos@looma.com",
                "luca.valastro@looma.com",
                "elena.vasquez@looma.com",
                "raj.patel@looma.com",
                "yuki.tanaka@looma.com"
            };

            var results = new List<object>();

            foreach (var email in producerEmails)
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
                if (user == null)
                {
                    results.Add(new { email, status = "User not found" });
                    continue;
                }

                var roles = await _context.UserRoles
                    .Include(ur => ur.Role)
                    .Where(ur => ur.UserId == user.Id)
                    .Select(ur => ur.Role.Name)
                    .ToListAsync();

                results.Add(new
                {
                    email,
                    userId = user.Id,
                    firstName = user.FirstName,
                    lastName = user.LastName,
                    roles = roles,
                    hasArtisanRole = roles.Contains("Artisan Owner")
                });
            }

            return Ok(results);
        }
    }
}
