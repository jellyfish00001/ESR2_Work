using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Analysis_Document.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;

namespace Analysis_Document.Controllers
{
    [Route("login/")]
    public class AuthController: ControllerBase
    {
        /**
            * Handle user login and generate JWT token upon successful authentication.
            * @param login The login credentials containing username and password.
            * @return An IActionResult containing the JWT token or an error message.
            */
     [HttpPost]
    public IActionResult Login([FromBody] Login login)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // 檢查用戶名密碼 (這裡假設是成功的)
        if (login.Username != "ocrservice" || login.Password != "ocr123serviceabc")
        {
            return Unauthorized();
        }
        
        var claims = new[]
        {
           // new Claim(JwtRegisteredClaimNames.Sub, login.Username),
            new Claim(JwtRegisteredClaimNames.Name, login.Username),
            //new Claim(JwtRegisteredClaimNames.Email, "oscar_mail"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat, DateTime.Now.ToString(), ClaimValueTypes.Integer64)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("wistronocrjlfogedlfrnvpsirigruepeiruwegd"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "wistron",
            audience: "wistron_ocr",
            claims: claims,
            expires: DateTime.Now.AddMinutes(300),
            signingCredentials: creds);

        return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
    }
    }
}