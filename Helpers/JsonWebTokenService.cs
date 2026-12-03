using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using TireInventory.Models;

namespace TireInventory.Helpers
{
    public class JsonWebTokenService : IJsonWebTokenService
    {
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly UserManager<ApplicationUser> userManager;

        public JsonWebTokenService(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager)
        {
            this.signInManager = signInManager;
            this.userManager = userManager;
        }

        public async Task<TokenDto> GenerateTokenAsync(string userName, string password)
        {
            var signInResult = await signInManager.PasswordSignInAsync(userName, password, false, false);
            if (signInResult.Succeeded)
            {
                var user = await userManager.FindByNameAsync(userName);
                if (user == null) throw new UnauthorizedAccessException();

                var claims = new List<Claim>
                {
                    new(ClaimTypes.NameIdentifier, user.Id),
                    new(ClaimTypes.Name, user.UserName ?? userName)
                };
                var roles = await userManager.GetRolesAsync(user);
                claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

                var signingkey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("this-is-signing-key this-is-signing-key this-is-signing-key"));
                var signingCredentials = new SigningCredentials(signingkey, SecurityAlgorithms.HmacSha256);
                var jwt = new JwtSecurityToken(
                    claims: claims,
                    signingCredentials: signingCredentials,
                    expires: DateTime.UtcNow.AddMinutes(30));
                //string token = new JwtSecurityTokenHandler().WriteToken(jwt);
                return new TokenDto(new JwtSecurityTokenHandler().WriteToken(jwt),
                jwt.ValidTo, "Bearer");
            }
            //else if (signInResult.Succeed)
            else throw new UnauthorizedAccessException();
        }
    }
}
