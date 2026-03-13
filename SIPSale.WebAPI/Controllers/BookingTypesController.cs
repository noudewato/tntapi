using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SIPSale.Application.Dtos.BookingTypes;
using SIPSale.Domain.Interfaces;

namespace SIPSale.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingTypesController : BaseController
{
    
    public BookingTypesController(IMapper mapper, IUnitOfWork unitOfWork) : base(mapper, unitOfWork)
    {
    }

    [HttpGet("")]
    public async Task<IActionResult> GetAllBookingTypes()
    {
        try
        {
            var bookingTypes = await _unitOfWork.BookingTypes.GetAll();
            return Ok(bookingTypes);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBookingTypeById(int id)
    {
        try
        {
            var bookingType = await _unitOfWork.BookingTypes.GetById(id);
            if (bookingType == null)
                return NotFound("Booking type not found");
            
            return Ok(bookingType);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpPost("")]
    public async Task<IActionResult> CreateBookingType([FromBody] BookingTypesDto bookingTypeRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");

        try
        {
            // Map the BookingType entity
            var createdBookingType = _mapper.Map<Domain.Entities.BookingType>(bookingTypeRequest);
            await _unitOfWork.BookingTypes.Add(createdBookingType);
            
            await _unitOfWork.CompleteAsync();
            
            return CreatedAtAction(nameof(GetBookingTypeById), new { id = createdBookingType.Id }, createdBookingType);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBookingType(int id, [FromBody] BookingTypesDto updateBookingTypeRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");

        try
        {
            var existingBookingType = await _unitOfWork.BookingTypes.GetById(id);
            if (existingBookingType == null)
                return NotFound("Booking type not found");

            // Map the updated properties
            _mapper.Map(updateBookingTypeRequest, existingBookingType);
            
            await _unitOfWork.BookingTypes.Update(existingBookingType);
            await _unitOfWork.CompleteAsync();
            
            return Ok(existingBookingType); // Return 204 No Content on successful update
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBookingType(int id)
    {
        try
        {
            var bookingType = await _unitOfWork.BookingTypes.GetById(id);
            if (bookingType == null)
                return NotFound("Booking type not found");

            await _unitOfWork.BookingTypes.Delete(bookingType);
            await _unitOfWork.CompleteAsync();
            
            return NoContent(); // Return 204 No Content on successful deletion
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
}