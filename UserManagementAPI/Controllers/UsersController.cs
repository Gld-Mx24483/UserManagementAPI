using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        // In-memory storage for demonstration purposes
        private static List<User> _users = new List<User>
        {
            new User { Id = 1, Name = "John Doe", Email = "john@example.com", Role = "Admin", CreatedAt = DateTime.Now },
            new User { Id = 2, Name = "Jane Smith", Email = "jane@example.com", Role = "User", CreatedAt = DateTime.Now }
        };
        private static int _nextId = 3;

        /// <summary>
        /// GET: api/users - Retrieve all users
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<User>> GetAllUsers()
        {
            try
            {
                return Ok(_users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Error retrieving users: {ex.Message}" });
            }
        }

        /// <summary>
        /// GET: api/users/{id} - Retrieve a specific user by ID
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<User> GetUserById(int id)
        {
            try
            {
                var user = _users.FirstOrDefault(u => u.Id == id);

                if (user == null)
                {
                    return NotFound(new { error = $"User with ID {id} not found." });
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Error retrieving user: {ex.Message}" });
            }
        }

        /// <summary>
        /// POST: api/users - Create a new user
        /// </summary>
        [HttpPost]
        public ActionResult<User> CreateUser([FromBody] CreateUserRequest request)
        {
            try
            {
                // Validate user input
                if (string.IsNullOrWhiteSpace(request.Name))
                {
                    return BadRequest(new { error = "Name is required and cannot be empty." });
                }

                if (string.IsNullOrWhiteSpace(request.Email))
                {
                    return BadRequest(new { error = "Email is required and cannot be empty." });
                }

                // Validate email format
                if (!IsValidEmail(request.Email))
                {
                    return BadRequest(new { error = "Invalid email format." });
                }

                // Check for duplicate email
                if (_users.Any(u => u.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase)))
                {
                    return Conflict(new { error = "A user with this email already exists." });
                }

                var newUser = new User
                {
                    Id = _nextId++,
                    Name = request.Name.Trim(),
                    Email = request.Email.Trim().ToLower(),
                    Role = string.IsNullOrWhiteSpace(request.Role) ? "User" : request.Role.Trim(),
                    CreatedAt = DateTime.Now
                };

                _users.Add(newUser);

                return CreatedAtAction(nameof(GetUserById), new { id = newUser.Id }, newUser);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Error creating user: {ex.Message}" });
            }
        }

        /// <summary>
        /// PUT: api/users/{id} - Update an existing user
        /// </summary>
        [HttpPut("{id}")]
        public ActionResult<User> UpdateUser(int id, [FromBody] UpdateUserRequest request)
        {
            try
            {
                var user = _users.FirstOrDefault(u => u.Id == id);

                if (user == null)
                {
                    return NotFound(new { error = $"User with ID {id} not found." });
                }

                // Validate input
                if (!string.IsNullOrWhiteSpace(request.Name))
                {
                    user.Name = request.Name.Trim();
                }

                if (!string.IsNullOrWhiteSpace(request.Email))
                {
                    if (!IsValidEmail(request.Email))
                    {
                        return BadRequest(new { error = "Invalid email format." });
                    }

                    // Check for duplicate email (excluding current user)
                    if (_users.Any(u => u.Id != id && u.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase)))
                    {
                        return Conflict(new { error = "A user with this email already exists." });
                    }

                    user.Email = request.Email.Trim().ToLower();
                }

                if (!string.IsNullOrWhiteSpace(request.Role))
                {
                    user.Role = request.Role.Trim();
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Error updating user: {ex.Message}" });
            }
        }

        /// <summary>
        /// DELETE: api/users/{id} - Delete a user
        /// </summary>
        [HttpDelete("{id}")]
        public ActionResult DeleteUser(int id)
        {
            try
            {
                var user = _users.FirstOrDefault(u => u.Id == id);

                if (user == null)
                {
                    return NotFound(new { error = $"User with ID {id} not found." });
                }

                _users.Remove(user);

                return Ok(new { message = $"User with ID {id} has been deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Error deleting user: {ex.Message}" });
            }
        }

        /// <summary>
        /// Helper method to validate email format
        /// </summary>
        private bool IsValidEmail(string email)
        {
            try
            {
                var emailValidator = new EmailAddressAttribute();
                return emailValidator.IsValid(email);
            }
            catch
            {
                return false;
            }
        }
    }

    // Request DTOs for validation
    public class CreateUserRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class UpdateUserRequest
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
    }
}