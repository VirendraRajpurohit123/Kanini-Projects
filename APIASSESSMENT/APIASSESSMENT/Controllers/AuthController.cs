using APIASSESSMENT.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace APIwithoutJunctionModel.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly AssessmentDBContext _context;
        private readonly SymmetricSecurityKey _key;

        public TokenController(AssessmentDBContext context, IConfiguration config)
        {
            _context = context;
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]));
        }

        [HttpPost("login")]
        public IActionResult GenerateToken(User loginUser)
        {
            // Validate username and password
            var user = ValidateUser(loginUser.username, loginUser.password);

            if (user == null)
                return Unauthorized("Invalid username or password");

            // Create claims for JWT
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.NameId, user.username)
            };

            // Add role claim from DB
            if (!string.IsNullOrEmpty(user.role))
            {
                claims.Add(new Claim(ClaimTypes.Role, user.role));
            }

            // Generate token
            var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddMinutes(30),
                SigningCredentials = creds
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var jwt = tokenHandler.WriteToken(token);

            // Return token with basic user info
            return Ok(new
            {
                token = jwt,
                username = user.username,
                role = user.role
            });
        }

        private User? ValidateUser(string username, string password)
        {
            return _context.Users.FirstOrDefault(u => u.username == username && u.password == password);
        }
    }


}
