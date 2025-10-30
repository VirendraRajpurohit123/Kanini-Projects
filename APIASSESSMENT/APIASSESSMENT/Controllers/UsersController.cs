using APIASSESSMENT.Model;
using Microsoft.AspNetCore.Mvc;

namespace APIASSESSMENT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AssessmentDBContext _context;

        public UserController(AssessmentDBContext context)
        {
            _context = context;
        }

        // GET: api/user
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var users = _context.Users.ToList();
            return Ok(users);
        }

        // GET: api/user/5
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
                return NotFound("User not found.");

            return Ok(user);
        }

        // POST: api/user
        [HttpPost]
        public IActionResult AddUser([FromBody] User user)
        {
            if (user == null)
                return BadRequest("Invalid data.");

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok(new { message = "User added successfully." });
        }

        // PUT: api/user/5
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
        {
            var existingUser = _context.Users.Find(id);
            if (existingUser == null)
                return NotFound("User not found.");

            existingUser.username = updatedUser.username;
            existingUser.password = updatedUser.password;
            existingUser.role = updatedUser.role;

            _context.SaveChanges();
            return Ok(new { message = "User updated successfully." });
        }

        // DELETE: api/user/5
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
                return NotFound("User not found.");

            _context.Users.Remove(user);
            _context.SaveChanges();
            return Ok(new { message = "User deleted successfully." });
        }
    }
}
