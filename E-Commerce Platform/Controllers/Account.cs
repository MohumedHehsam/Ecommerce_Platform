using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

[ApiController]
[Route("[Controller]")]
[Tags("Accounts")]
public class AccountController(IMapper mapper, IConfiguration _configuration, ApplicationDbContext context) : ControllerBase
{
    [HttpPost("Login")]
    public ActionResult Login(UserLoginDto user)
    {
        var foundUser = context.Users.FirstOrDefault(x => x.Email == user.Email);
        if (foundUser is not null)
        {
            ModelState.AddModelError("","User Doesn't Exist");
        }

        if(ModelState.ErrorCount > 0 )
        return BadRequest(ModelState);
        return Ok($"JWT = {GenerateToken(foundUser.FullName,foundUser.Email,foundUser.Id)}");
    }
    [HttpPost("Register")]
    public ActionResult Register(UserRegisterDto user)
    {
        var foundUser = context.Users.FirstOrDefault(x => x.Email == user.Email);
         if (foundUser is not null)
        {
            ModelState.AddModelError("","User Already Exist");
        }
        return Ok($"JWT = {GenerateToken(foundUser.FullName,foundUser.Email,foundUser.Id)}");
    }
    private string? GenerateToken(string userName, string email,int userId)
    {
        var secret = _configuration["JwtConfig:Secret"];
        var issuer = _configuration["JwtConfig:ValidIssuer"];
        var audience = _configuration["JwtConfig:ValidAudiences"];

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.
    GetBytes(secret));
        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, userName),
            new Claim(ClaimTypes.Email, email)
        }),
            Expires = DateTime.UtcNow.AddDays(1),
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = new SigningCredentials(signingKey,
    SecurityAlgorithms.HmacSha256Signature)
        };
        var securityToken = tokenHandler.
        CreateToken(tokenDescriptor);
        var token = tokenHandler.WriteToken(securityToken);
        return token;
    }
}