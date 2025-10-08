using Academy.Users.Application.Services.JwtServices;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace Academy.Users.Infrastructure.Services.JwtServices;

public class JwtService : IJwtService
{
    private readonly IConfiguration _configuration;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
    }

    public string GenerateToken(string email, int userId)
    {
        try
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");

            if (!jwtSettings.Exists())
                throw new InvalidOperationException("No se encontró la sección JwtSettings en appsettings.json");

            var secretKey = jwtSettings["Secret"];
            var issuer = jwtSettings["Issuer"];
            var audience = jwtSettings["Audience"];

            // Controlamos si ExpiresInMinutes es nulo o no numérico
            var expiresInStr = jwtSettings["ExpiresInMinutes"];
            if (!int.TryParse(expiresInStr, out int expiresIn))
                expiresIn = 60; // valor por defecto

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                    new Claim(JwtRegisteredClaimNames.Sub, email),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim("UserId", userId.ToString())
                };

            var token = new JwtSecurityToken(
                issuer,
                audience,
                claims,
                expires: DateTime.UtcNow.AddMinutes(expiresIn),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        catch (Exception ex)
        {
            // Mostramos el error real en consola para debug
            Console.WriteLine($"❌ Error generando token: {ex.Message}");
            throw;
        }
    }
}
