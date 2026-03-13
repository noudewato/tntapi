using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SIPSale.Application.Dtos.BookingAddOnOptions;
using SIPSale.Domain.Interfaces;

namespace SIPSale.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingAddOnOptionsController : BaseController
{
    
    public BookingAddOnOptionsController(IMapper mapper, IUnitOfWork unitOfWork) : base(mapper, unitOfWork)
    {
    }

    // Add methods for handling booking add-on options here
    // For example:
    
    [HttpGet("")]
    public async Task<IActionResult> GetAllBookingAddOnOptions()
    {
        try
        {
            var options = await _unitOfWork.BookingAddOnOptions.GetAll();
            return Ok(options);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBookingAddOnOptionById(int id)
    {
        try
        {
            var option = await _unitOfWork.BookingAddOnOptions.GetById(id);
            if (option == null)
                return NotFound("Booking add-on option not found");
            
            return Ok(option);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpPost("")]
    public async Task<IActionResult> CreateBookingAddOnOption([FromBody] BookingAddOnOptionDto optionRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");

        try
        {
            // Map the BookingAddOnOption entity
            var createdOption = _mapper.Map<Domain.Entities.BookingAddOnOption>(optionRequest);
            await _unitOfWork.BookingAddOnOptions.Add(createdOption);
            
            await _unitOfWork.CompleteAsync();
            return CreatedAtAction(nameof(GetBookingAddOnOptionById), new { id = createdOption.Id }, createdOption);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBookingAddOnOption(int id, [FromBody] BookingAddOnOptionDto updateOptionRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");

        try
        {
            var existingOption = await _unitOfWork.BookingAddOnOptions.GetById(id);
            if (existingOption == null)
                return NotFound("Booking add-on option not found");

            // Map the updated properties
            _mapper.Map(updateOptionRequest, existingOption);
            await _unitOfWork.CompleteAsync();
            
            return Ok(existingOption);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBookingAddOnOption(int id)
    {
        try
        {
            var existingOption = await _unitOfWork.BookingAddOnOptions.GetById(id);
            if (existingOption == null)
                return NotFound("Booking add-on option not found");

            await _unitOfWork.BookingAddOnOptions.Delete(existingOption);
            await _unitOfWork.CompleteAsync();
            
            return NoContent(); // 204 No Content
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
}