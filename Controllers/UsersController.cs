using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.DTOs;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    // Demo storage: data resets when the application restarts.
    private static readonly List<User> Users = new()
    {
        new User { Id = 1, Name = "Ayesha Khan", Email = "ayesha@example.com", Age = 24 },
        new User { Id = 2, Name = "Ali Ahmed", Email = "ali@example.com", Age = 27 }
    };

    private static int _nextId = 3;
    private static readonly object LockObject = new();

    // GET: api/users
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll()
    {
        lock (LockObject)
        {
            return Ok(Users);
        }
    }

    // GET: api/users/1
    [HttpGet("{id:int}")]
    public ActionResult<User> GetById(int id)
    {
        lock (LockObject)
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            return user is null ? NotFound(new { message = $"User with ID {id} was not found." }) : Ok(user);
        }
    }

    // POST: api/users
    [HttpPost]
    public ActionResult<User> Create(CreateUserRequest request)
    {
        lock (LockObject)
        {
            if (Users.Any(u => u.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase)))
                return Conflict(new { message = "A user with this email already exists." });

            var user = new User
            {
                Id = _nextId++,
                Name = request.Name.Trim(),
                Email = request.Email.Trim().ToLowerInvariant(),
                Age = request.Age,
                CreatedAtUtc = DateTime.UtcNow
            };

            Users.Add(user);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
    }

    // PUT: api/users/1
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UpdateUserRequest request)
    {
        lock (LockObject)
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user is null)
                return NotFound(new { message = $"User with ID {id} was not found." });

            if (Users.Any(u => u.Id != id &&
                u.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase)))
                return Conflict(new { message = "Another user already uses this email." });

            user.Name = request.Name.Trim();
            user.Email = request.Email.Trim().ToLowerInvariant();
            user.Age = request.Age;

            return NoContent();
        }
    }

    // DELETE: api/users/1
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        lock (LockObject)
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user is null)
                return NotFound(new { message = $"User with ID {id} was not found." });

            Users.Remove(user);
            return NoContent();
        }
    }
}
