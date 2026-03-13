using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SIPSale.Application.Dtos.Users;
using SIPSale.Domain.Entities;
using SIPSale.Domain.Interfaces;

namespace SIPSale.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : BaseController
{
    
    
    public UsersController(IMapper mapper, IUnitOfWork unitOfWork) : base(mapper, unitOfWork)
    {
        
    }
    
    [HttpGet("")]
    public async Task<IActionResult> GetAllUsers()
    {
        try
        {
            var users = await _unitOfWork.Users.GetAll();
            if (users == null || !users.Any())
                return NotFound("No users found");
            var userWithData = users.Select(user => new UserResponse()
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                IsAdmin = user.IsAdmin,
                CreatedAt = user.CreatedAt,
                UpdatedBy = user.UpdatedBy,
                // UpdatedByName = user.UpdatedBy.HasValue 
                //     ? _unitOfWork.Users.GetById(user.UpdatedBy.Value).Result.FullName : null,
            });
            return Ok(userWithData);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpGet("email/{email}")]
    public async Task<IActionResult> GetUserByEmail(string email)
    {
        try
        {
            var user = await _unitOfWork.Users.GetByEmail(email);
            if (user == null)
                return NotFound($"User with email '{email}' not found");

            return Ok(user);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById(int id)
    {
        try
        {
            var user = await _unitOfWork.Users.GetById(id);
            if (user == null)
                return NotFound("User not found");
            
            return Ok(user);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpPost("")]
    public async Task<IActionResult> CreateUser([FromBody] UserDto userRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");
        
        try
        {
            // Map the User entity
            var createdUser = _mapper.Map<Domain.Entities.User>(userRequest);
            await _unitOfWork.Users.Add(createdUser);
            
            await _unitOfWork.CompleteAsync();
            
            return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id }, createdUser);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UserDto updateUserRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");
        
        try
        {
            var existingUser = await _unitOfWork.Users.GetById(id);
            if (existingUser == null)
                return NotFound("User not found");
            var updatedUser = _mapper.Map<User>(updateUserRequest);
            await _unitOfWork.Users.Update(updatedUser);
            // Map the updated properties
            _mapper.Map(updateUserRequest, existingUser);
            
            await _unitOfWork.CompleteAsync();
            
            return Ok(existingUser);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        try
        {
            var user = await _unitOfWork.Users.GetById(id);
            if (user == null)
                return NotFound("User not found");
            
            await _unitOfWork.Users.Delete(user);
            await _unitOfWork.CompleteAsync();
            
            return NoContent(); // 204 No Content
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserLoginDto loginRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid login data provided");
        
        try
        {
            var user = await _unitOfWork.Users.Login(loginRequest.Email, loginRequest.Password);
            if (user == null)
                return Unauthorized("Invalid email or password");

            var userData = new
            {
                Id = user.UserData.Id,
                FullName = user.UserData.FullName,
                Email = user.UserData.Email,
                isAdmin = user.UserData.IsAdmin,
            };
            
            // Generate JWT token or any other authentication mechanism here
            
            return Ok(new {Token = user.Token, UserData = userData}); // Return user data or token
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        if (string.IsNullOrEmpty(request.CurrentPassword) || string.IsNullOrEmpty(request.NewPassword))
            return BadRequest("Current password and new password are required.");

        try
        {
            var user = await _unitOfWork.Users.GetById(request.UserId);
            if (user == null)
                return NotFound("User not found");

            // Validate current password
            if (!user.Password.Equals(request.CurrentPassword)) // Replace with proper password hashing comparison
                return BadRequest("Current password is incorrect.");

            // Update password
            user.Password = request.NewPassword; // Replace with proper password hashing
            await _unitOfWork.Users.Update(user);
            await _unitOfWork.CompleteAsync();

            return Ok("Password changed successfully.");
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }

    
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        if (request.UserId == null)
            return BadRequest("Email is required.");

        try
        {
            var user = await _unitOfWork.Users.GetById(request.UserId);
            if (user == null)
                return NotFound("User not found");

            // Reset password to default value
            user.Password = "12345"; // Replace with proper password hashing
            await _unitOfWork.Users.Update(user);
            await _unitOfWork.CompleteAsync();

            return Ok("Password successfully reset.");
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
}