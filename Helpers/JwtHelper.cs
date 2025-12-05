using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using LockerManagementSystem.Models;

namespace LockerManagementSystem.Helpers;

public class JwtHelper
{
    private readonly IConfiguration _configuration;

    public JwtHelper(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(User user)
    {
        //read JWT settings from appsettings.json
        var secretKey = _configuration["JwtSettings:SecretKey"] 
                        ?? throw new InvalidOperationException("JWT Secret Key not configured");
        var issuer = _configuration["JwtSettings:Issuer"];
        var audience = _configuration["JwtSettings:Audience"];
        var expiryMinutes = int.Parse(_configuration["JwtSettings:ExpiryMinutes"] ?? "60");

        //create security key and credentials for signing
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        //define what should be in claims (user info stored in token)
        //adding many claims to be safe just in casse
        var claims = new[]
        {
            //user ID in 3 different formats to handle all cases
            new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),      //JWT 
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),        //.NET standard
            new Claim("userId", user.UserId.ToString()),                         //Custom
            
            //email in 2 formats
            new Claim(JwtRegisteredClaimNames.Email, user.Email),                //JWT 
            new Claim(ClaimTypes.Email, user.Email),                             //.NET 
            
            //name in 2 formats
            new Claim(ClaimTypes.Name, user.FullName),                           //.NET 
            new Claim("name", user.FullName),                                    // Custom
            
            //role in 2 formats
            new Claim(ClaimTypes.Role, user.Role),                               //.NET 
            new Claim("role", user.Role),                                        //custom
            
            //unique token ID
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        //create the JWT token obj
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials
        );

        //convert token obj to string JWT
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public int GetUserIdFromToken(ClaimsPrincipal user)
    {
        //trying multiple claim types to find the user ID
        string? userIdClaim = null;
        
        // 1 .NET
        userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        //2 JWT's standard "sub" claim
        if (string.IsNullOrEmpty(userIdClaim))
        {
            userIdClaim = user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        }
        
        //3 if still not found try raw string "sub"
        if (string.IsNullOrEmpty(userIdClaim))
        {
            userIdClaim = user.FindFirst("sub")?.Value;
        }
        
        //4 still not found try "userId" custom claim
        if (string.IsNullOrEmpty(userIdClaim))
        {
            userIdClaim = user.FindFirst("userId")?.Value;
        }

        //if user ID claim found then convert it to int
        if (!string.IsNullOrEmpty(userIdClaim))
        {
            return int.Parse(userIdClaim);
        }

        // Upto here if user was niot found then
        //show claims we have for debugging
        var allClaims = new List<string>();
        foreach (var claim in user.Claims)
        {
            allClaims.Add($"{claim.Type}: {claim.Value}");
        }
        
        throw new UnauthorizedAccessException(
            $"User ID not found in token. Available claims: {string.Join(", ", allClaims)}");
    }
}