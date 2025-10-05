using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TodoAPI.Model;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    

    private readonly AppDbContext _context;

    //code for the JWT token
    private readonly IConfiguration _configuration;

    public AuthController(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration=configuration;   
    }

    // POST /api/auth/signup

    [HttpPost("signup")]
   
  public async Task<IActionResult> Signup([FromBody] SignupModel signupModel)
    {

        if (string.IsNullOrWhiteSpace(signupModel.Username) ||
            string.IsNullOrWhiteSpace(signupModel.Email) ||
            string.IsNullOrWhiteSpace(signupModel.Password))
        {
            return BadRequest("Username, Email, and Password are required.");
        }

        // Check if user already exists
        if (await _context.Users.AnyAsync(u => u.Email == signupModel.Email))
        {
            return BadRequest(new { message = "User with this email already exists." });
        }

        // Simulate password hashing (replace with secure hashing like BCrypt in production)

        //var hashedPassword = BCrypt.Net.BCrypt.HashPassword(signupModel.Password);
        var hashedpassword = signupModel.Password;
       

        try
        {


            // Create a new user
            var user = new User
            {
                Username = signupModel.Username,
                Email = signupModel.Email,
                PasswordHash =signupModel.Password
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Signup successful." });
            
        }
        catch (ArgumentException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }




    [HttpPost("login")]
    
   public async Task<IActionResult> Login([FromBody] LoginModel loginModel)
    {


        if (string.IsNullOrEmpty(loginModel.Email) || string.IsNullOrEmpty(loginModel.Password) || string.IsNullOrEmpty(loginModel.Username))
        {
            return BadRequest(new { message = "Username,Email and password are required." });
        }

        /*var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginModel.Email);

        // Check if user exists and verify password
        if (user == null || !BCrypt.Net.BCrypt.Verify(loginModel.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "Invalid email or password." });
        }

        if (user == null || !BCrypt.Net.BCrypt.Verify(loginModel.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "Invalid email or password." });
        }*/


        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username==loginModel.Username && u.Email == loginModel.Email && u.PasswordHash == loginModel.Password);


        if (user == null)
        {
            return Unauthorized("Invalid email or password");
        }


        // Generate JWT Token
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Email, user.Email)
                }),
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            Issuer =  _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"]
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(token);

        return Ok(new { Token = tokenString });
    }

    public class SignupModel
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class LoginModel
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

}



