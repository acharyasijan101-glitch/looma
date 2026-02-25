using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoomaBackend.Data;
using LoomaBackend.Models;

namespace LoomaBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PermissionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PermissionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/permissions
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetPermissions()
        {
            var permissions = await _context.Permissions
                .OrderBy(p => p.Category)
                .ThenBy(p => p.Name)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Resource,
                    p.Action,
                    p.Scope,
                    p.Description,
                    p.Category
                })
                .ToListAsync();

            return Ok(permissions);
        }

        // GET: api/permissions/grouped
        [HttpGet("grouped")]
        public async Task<ActionResult<object>> GetPermissionsGrouped()
        {
            var permissions = await _context.Permissions
                .OrderBy(p => p.Category)
                .ThenBy(p => p.Name)
                .ToListAsync();

            var grouped = permissions
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Permissions = g.Select(p => new
                    {
                        p.Id,
                        p.Name,
                        p.Resource,
                        p.Action,
                        p.Scope,
                        p.Description
                    })
                });

            return Ok(grouped);
        }

        // GET: api/permissions/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Permission>> GetPermission(int id)
        {
            var permission = await _context.Permissions.FindAsync(id);

            if (permission == null)
            {
                return NotFound();
            }

            return Ok(permission);
        }

        // POST: api/permissions
        [HttpPost]
        public async Task<ActionResult<Permission>> CreatePermission([FromBody] CreatePermissionDto dto)
        {
            var permission = new Permission
            {
                Name = dto.Name,
                Resource = dto.Resource,
                Action = dto.Action,
                Scope = dto.Scope,
                Description = dto.Description,
                Category = dto.Category
            };

            _context.Permissions.Add(permission);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPermission), new { id = permission.Id }, permission);
        }

        // PUT: api/permissions/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePermission(int id, [FromBody] UpdatePermissionDto dto)
        {
            var permission = await _context.Permissions.FindAsync(id);
            if (permission == null)
            {
                return NotFound();
            }

            permission.Name = dto.Name;
            permission.Resource = dto.Resource;
            permission.Action = dto.Action;
            permission.Scope = dto.Scope;
            permission.Description = dto.Description;
            permission.Category = dto.Category;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/permissions/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePermission(int id)
        {
            var permission = await _context.Permissions.FindAsync(id);
            if (permission == null)
            {
                return NotFound();
            }

            // Check if permission is used by any roles
            var isUsed = await _context.RolePermissions.AnyAsync(rp => rp.PermissionId == id);
            if (isUsed)
            {
                return BadRequest(new { message = "Cannot delete permission that is assigned to roles" });
            }

            _context.Permissions.Remove(permission);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/permissions/categories
        [HttpGet("categories")]
        public async Task<ActionResult<IEnumerable<string>>> GetCategories()
        {
            var categories = await _context.Permissions
                .Select(p => p.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            return Ok(categories);
        }
    }

    public class CreatePermissionDto
    {
        public string Name { get; set; } = string.Empty;
        public string Resource { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string? Scope { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
    }

    public class UpdatePermissionDto
    {
        public string Name { get; set; } = string.Empty;
        public string Resource { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string? Scope { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
    }
}
