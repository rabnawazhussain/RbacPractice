using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RbacPractice.Api.Domain;
using System.Security.Claims;
using System.Text;

namespace RbacPractice.Api.Services
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly JwtSettings _jwtSettings;
        private readonly IUserManagementService _userService;

        public JwtTokenService(IOptions<JwtSettings> jwtSettings, IUserManagementService userService)
        {
            _jwtSettings = jwtSettings.Value;
            _userService = userService;
        }

        public async Task<string> GenerateTokenAsync(UserId userId, string email)
        {
            var user = await _userService.GetUserWithRolesAndPermissionsAsync(userId);
            if (user == null) throw new Exception("User not found");

             var claims = new List<Claim>
                {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Email, user.Email),
                new("tenant_id", user.TenantId.ToString())
                };
            foreach (var role in user.Roles) claims.Add(new Claim(ClaimTypes.Role, role));
            foreach (var perm in user.Permissions) claims.Add(new Claim("permission", perm));
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);


            var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
            signingCredentials: creds
            );
            Console.WriteLine($"[JwtTokenService] ExpirationMinutes = {_jwtSettings.ExpirationMinutes}");

            return new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(token);
        }
     }
}
