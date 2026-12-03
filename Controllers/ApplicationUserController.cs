using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TireInventory.Data;
using TireInventory.Helpers;
using TireInventory.Models;

namespace TireInventory.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationUserController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDBContext _context;

        public ApplicationUserController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDBContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        // GET: api/ApplicationUser/roles
        [Authorize(Roles = "Admin")]
        [HttpGet("roles")]
        public async Task<ActionResult<IEnumerable<string>>> GetRoles()
        {
            var roles = await _roleManager.Roles
                .OrderBy(r => r.Name)
                .Select(r => r.Name ?? string.Empty)
                .ToListAsync();

            return Ok(roles);
        }

        //// GET: api/ApplicationUser
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<IdentityUserDto>>> GetUsers()
        //{
        //    var users = await _userManager.Users.ToListAsync();
        //    var result = new List<IdentityUserDto>();

        //    foreach (var u in users)
        //    {
        //        var roles = (await _userManager.GetRolesAsync(u)).ToList();
        //        result.Add(new IdentityUserDto
        //        {
        //            Id = u.Id,
        //            UserName = u.UserName ?? string.Empty,
        //            FirstName = u.FirstName ?? string.Empty,
        //            LastName = u.LastName ?? string.Empty,
        //            IsActive = u.IsActive,
        //            LocationId = u.LocationId,
        //            Email = u.Email ?? string.Empty,
        //            Roles = roles
        //        });
        //    }

        //    return Ok(result);
        //}

        // GET: api/ApplicationUser
        [Authorize(Roles = "Admin")]
        [HttpGet]       
        public async Task<ActionResult<IEnumerable<IdentityUserDto>>> GetUsers()
        {
            // 1. Fetch all users from the Identity database
            var users = await _userManager.Users.ToListAsync();

            // 2. Fetch all locations into server memory to prevent EF Core from 
            // generating modern 'WITH' or 'OPENJSON' syntax that SQL Server 2014 breaks on.
            var allLocations = await _context.LocationDetails.ToListAsync();

            // 3. Extract unique Location IDs from our user pool to filter the dictionary
            var userLocationIds = users.Select(u => u.LocationId).Distinct().ToHashSet();

            // 4. Build a fast lookup dictionary in-memory
            var locationsDict = allLocations
                .Where(l => userLocationIds.Contains(l.Id))
                .ToDictionary(l => l.Id, l => l.tbld_LocationName);
            var locationsAddr1Dict = allLocations
                .Where(l => userLocationIds.Contains(l.Id))
                .ToDictionary(l => l.Id, l => l.tbld_Address1);
            var locationsAddr2Dict = allLocations
                .Where(l => userLocationIds.Contains(l.Id))
                .ToDictionary(l => l.Id, l => l.tbld_Address2);

            var result = new List<IdentityUserDto>();

            // 5. Map users and their roles to the final DTO list
            foreach (var u in users)
            {
                var roles = (await _userManager.GetRolesAsync(u)).ToList();

                // Safely look up the location name from our in-memory dictionary
                locationsDict.TryGetValue(u.LocationId, out var locationName);
                locationsAddr1Dict.TryGetValue(u.LocationId, out var tbld_Address1);
                locationsAddr2Dict.TryGetValue(u.LocationId, out var tbld_Address2);

                result.Add(new IdentityUserDto
                {
                    Id = u.Id,
                    UserName = u.UserName ?? string.Empty,
                    FirstName = u.FirstName ?? string.Empty,
                    LastName = u.LastName ?? string.Empty,
                    IsActive = u.IsActive,
                    LocationId = u.LocationId,
                    LocationName = locationName ?? "Unknown Location", // Mapped from database table
                    tbld_Address1 = tbld_Address1 ?? "", // Mapped from database table
                    tbld_Address2 = tbld_Address2 ?? "", // Mapped from database table
                    Email = u.Email ?? string.Empty,
                    Roles = roles
                });
            }

            return Ok(result);
        }

        //// GET: api/ApplicationUser/{id}
        //[HttpGet("{id}")]
        //public async Task<ActionResult<IdentityUserDto>> GetUser(string id)
        //{
        //    var user = await _userManager.FindByIdAsync(id);
        //    if (user == null) return NotFound();

        //    var roles = (await _userManager.GetRolesAsync(user)).ToList();

        //    return Ok(new IdentityUserDto
        //    {
        //        Id = user.Id,
        //        UserName = user.UserName,
        //        FirstName = user.FirstName ?? string.Empty,
        //        LastName = user.LastName ?? string.Empty, 
        //        IsActive = user.IsActive,
        //        LocationId = user.LocationId,
        //        Email = user.Email,
        //        Roles = roles
        //    });
        //}

        // GET: api/ApplicationUser/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<IdentityUserDto>> GetUser(string id)
        {
            // 1. Find the user by ID
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // 2. Fetch the user's assigned roles
            var roles = (await _userManager.GetRolesAsync(user)).ToList();

            // 3. Look up the specific location name from LocationDetails safely
            var location = await _context.LocationDetails
                .FirstOrDefaultAsync(l => l.Id == user.LocationId);

            // 4. Return the fully mapped DTO
            return Ok(new IdentityUserDto
            {
                Id = user.Id,
                UserName = user.UserName ?? string.Empty,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                IsActive = user.IsActive,
                LocationId = user.LocationId,
                LocationName = location?.tbld_LocationName ?? "", // Mapped field safely handling nulls
                tbld_Address1 = location?.tbld_Address1 ?? "", // Mapped field safely handling nulls
                tbld_Address2 = location?.tbld_Address2 ?? "", // Mapped field safely handling nulls
                Email = user.Email ?? string.Empty,
                Roles = roles
            });
        }

        // GET: api/getbyusername/{username}
        [Authorize(Roles = "Admin")]
        [HttpGet("getbyusername/{username}")]
        public async Task<ActionResult<IdentityUserDto>> GetByUserName(string username)
        {
            // 1. Find the user by ID
            var user = await _userManager.FindByNameAsync(username);
            if (user == null) return NotFound();

            // 2. Fetch the user's assigned roles
            var roles = (await _userManager.GetRolesAsync(user)).ToList();

            // 3. Look up the specific location name from LocationDetails safely
            var location = await _context.LocationDetails
                .FirstOrDefaultAsync(l => l.Id == user.LocationId);

            // 4. Return the fully mapped DTO
            return Ok(new IdentityUserDto
            {
                Id = user.Id,
                UserName = user.UserName ?? string.Empty,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                IsActive = user.IsActive,
                LocationId = user.LocationId,
                LocationName = location?.tbld_LocationName ?? "Unknown Location", // Mapped field safely handling nulls
                Email = user.Email ?? string.Empty,
                Roles = roles
            });
        }


        // POST: api/ApplicationUser
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<IdentityUserDto>> CreateUser(CreateUserDto dto)
        {
            if (dto == null) return BadRequest();

            var user = new ApplicationUser
            {
                UserName = dto.UserName,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                IsActive = dto.IsActive,
                LocationId = dto.LocationId,
                Email = dto.Email
            };

            var createResult = await _userManager.CreateAsync(user, dto.Password);
            if (!createResult.Succeeded)
            {
                return BadRequest(createResult.Errors);
            }

            if (!string.IsNullOrWhiteSpace(dto.Role))
            {
                if (!await _roleManager.RoleExistsAsync(dto.Role))
                {
                    var roleResult = await _roleManager.CreateAsync(new IdentityRole(dto.Role));
                    if (!roleResult.Succeeded)
                    {
                        // rollback user creation on role creation failure
                        await _userManager.DeleteAsync(user);
                        return BadRequest(roleResult.Errors);
                    }
                }

                var addRoleResult = await _userManager.AddToRoleAsync(user, dto.Role);
                if (!addRoleResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user);
                    return BadRequest(addRoleResult.Errors);
                }
            }

            var roles = (await _userManager.GetRolesAsync(user)).ToList();

            var created = new IdentityUserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                IsActive = user.IsActive,
                LocationId = user.LocationId,
                Email = user.Email,
                Roles = roles
            };

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, created);
        }

        // PUT: api/ApplicationUser/{id}
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(string id, UpdateUserDto dto)
        {
            if (dto == null) return BadRequest();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            user.UserName = dto.UserName;
            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.IsActive = dto.IsActive;
            user.LocationId = dto.LocationId;
            user.Email = dto.Email;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded) return BadRequest(updateResult.Errors);

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passResult = await _userManager.ResetPasswordAsync(user, token, dto.Password);
                if (!passResult.Succeeded) return BadRequest(passResult.Errors);
            }

            if (!string.IsNullOrWhiteSpace(dto.Role))
            {
                if (!await _roleManager.RoleExistsAsync(dto.Role))
                {
                    var roleResult = await _roleManager.CreateAsync(new IdentityRole(dto.Role));
                    if (!roleResult.Succeeded) return BadRequest(roleResult.Errors);
                }

                var currentRoles = await _userManager.GetRolesAsync(user);
                if (!currentRoles.Contains(dto.Role))
                {
                    var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                    if (!removeResult.Succeeded) return BadRequest(removeResult.Errors);

                    var addResult = await _userManager.AddToRoleAsync(user, dto.Role);
                    if (!addResult.Succeeded) return BadRequest(addResult.Errors);
                }
            }

            return NoContent();
        }

        // POST: api/ApplicationUser/changepassword
        [HttpPost("changepassword")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            if (dto == null) return BadRequest();

            var user = await _userManager.FindByIdAsync(dto.UserId);
            if (user == null) return NotFound();

            // Use UserManager.ChangePasswordAsync which validates current password and applies password rules
            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!result.Succeeded) return BadRequest(result.Errors);

            return NoContent();
        }

        // DELETE: api/ApplicationUser/{id}
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            try
            {
                var deleteResult = await _userManager.DeleteAsync(user);
                if (!deleteResult.Succeeded) return BadRequest(deleteResult.Errors);
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.Message.Contains("DELETE statement conflicted with the REFERENCE constraint"))
                {
                    return StatusCode(409, new { message = Messages.GetRefKeyErrorMessage("ApplicationUser", ""), error = ex.InnerException?.Message ?? ex.Message });
                }
                return StatusCode(500, new { message = "An error occurred during deletion of user", error = ex.InnerException?.Message ?? ex.Message });
            }

            return NoContent();
        }
    }
}