using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Consumes("application/json")]  // CSRF mitigation: reject non-JSON content types
public class UsersController : ControllerBase
{
    private static readonly List<User> _users = new()
    {
        new User { Id = 1, Name = "Alice Johnson", Email = "alice@techhive.com", Role = "Admin" },
        new User { Id = 2, Name = "Bob Smith",    Email = "bob@techhive.com",   Role = "Employee" }
    };
    private static int _nextId = 3;
    private static readonly object _lock = new();

    // GET api/users
    [HttpGet]
    [Produces("application/json")]
    public ActionResult<IEnumerable<User>> GetAll()
    {
        try
        {
            return Ok(_users.ToList());
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    // GET api/users/{id}
    [HttpGet("{id}")]
    [Produces("application/json")]
    public ActionResult<User> GetById(int id)
    {
        try
        {
            if (id <= 0) return BadRequest("ID must be a positive integer.");
            var user = _users.FirstOrDefault(u => u.Id == id);
            return user is null ? NotFound($"User {id} not found.") : Ok(user);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    // POST api/users
    [HttpPost]
    [Produces("application/json")]
    public ActionResult<User> Create([FromBody] User user)
    {
        try
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Prevent duplicate emails
            if (_users.Any(u => u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
                return Conflict($"A user with email '{user.Email}' already exists.");

            lock (_lock)
            {
                user.Id = _nextId++;
            }
            user.CreatedAt = DateTime.UtcNow;  // Always set server-side
            _users.Add(user);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    // PUT api/users/{id}
    [HttpPut("{id}")]
    [Produces("application/json")]
    public ActionResult<User> Update(int id, [FromBody] User updated)
    {
        try
        {
            if (id <= 0) return BadRequest("ID must be a positive integer.");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user is null) return NotFound($"User {id} not found.");

            // Prevent email conflict with another user
            if (_users.Any(u => u.Id != id && u.Email.Equals(updated.Email, StringComparison.OrdinalIgnoreCase)))
                return Conflict($"Email '{updated.Email}' is already in use.");

            user.Name  = updated.Name;
            user.Email = updated.Email;
            user.Role  = updated.Role;
            // CreatedAt is intentionally NOT updated
            return Ok(user);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    // DELETE api/users/{id}
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        try
        {
            if (id <= 0) return BadRequest("ID must be a positive integer.");
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user is null) return NotFound($"User {id} not found.");

            _users.Remove(user);
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}
