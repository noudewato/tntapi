using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SIPSale.Application.Dtos.AddOns;
using SIPSale.Domain.Interfaces;

namespace SIPSale.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AddOnOptionsController : BaseController
{
    
    public AddOnOptionsController(IMapper mapper, IUnitOfWork unitOfWork) : base(mapper, unitOfWork)
    {
    }

    [HttpGet("")]
    public async Task<IActionResult> GetAllAddOnOptions()
    {
        try
        {
            var addOnOptions = await _unitOfWork.AddOnOptions.GetAll();
            if (addOnOptions == null || !addOnOptions.Any())
                return NotFound("No add-on options found");
            
            var addOnOptionsWithUsernames = addOnOptions.Select(option => new AddOnOptionResponse()
            {
                Id = option.Id,
                Name = option.Name,
                Description = option.Description,
                Price = option.Price,
                ImageUrl = option.ImageUrl,
                UpdatedBy = option.UpdatedBy,
                AddOnId = option.AddOnId,
                currencyId = option.CurrencyId ?? 0,
                currencyName = _unitOfWork.Currencies.GetById(option.CurrencyId.Value).Result.Name ?? "N/A",
                UpdatedByName = _unitOfWork.Users.GetById(option.UpdatedBy.Value).Result.FullName
            });
            // var updatedName =addOnOptions.First().Name;
            return Ok(addOnOptionsWithUsernames);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetAddOnOptionById(int id)
    {
        try
        {
            var addOnOption = await _unitOfWork.AddOnOptions.GetById(id);
            if (addOnOption == null)
                return NotFound("Add-on option not found");
            
            return Ok(addOnOption);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpPost("")]
    public async Task<IActionResult> CreateAddOnOption([FromBody] AddOnOptionDto addOnOptionRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");

        try
        {
            // Create the new business type
            var newAddOnOption = _mapper.Map<Domain.Entities.AddOnOption>(addOnOptionRequest);
            await _unitOfWork.AddOnOptions.Add(newAddOnOption);
            await _unitOfWork.CompleteAsync();
            
            return CreatedAtAction(nameof(GetAddOnOptionById), new { id = newAddOnOption.Id }, newAddOnOption);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAddOnOption(int id, [FromBody] AddOnOptionDto updateAddOnOptionRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");

        try
        {
            var existingAddOnOption = await _unitOfWork.AddOnOptions.GetById(id);
            if (existingAddOnOption == null)
                return NotFound("Add-on option not found");

            // Map the updated properties
            _mapper.Map(updateAddOnOptionRequest, existingAddOnOption);
            await _unitOfWork.AddOnOptions.Update(existingAddOnOption);
            await _unitOfWork.CompleteAsync();

            return Ok(existingAddOnOption);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchAddOnOption(int id, [FromBody] AddOnImageurl request)
    {
        try
        {
            var existingAddOn = await _unitOfWork.AddOnOptions.GetById(id);
            if (existingAddOn == null)
                return NotFound("AddOnOption not found");

            existingAddOn.ImageUrl = request.ImageUrl;

            await _unitOfWork.AddOnOptions.Update(existingAddOn);
            await _unitOfWork.CompleteAsync();
            return Ok(new { Message = "AddOnOption updated successfully", Status = existingAddOn.ImageUrl });
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }

    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAddOnOption(int id)
    {
        try
        {
            var existingAddOnOption = await _unitOfWork.AddOnOptions.GetById(id);
            if (existingAddOnOption == null)
                return NotFound("Add-on option not found");

            await _unitOfWork.AddOnOptions.Delete(existingAddOnOption);
            await _unitOfWork.CompleteAsync();

            return Ok(new { message = "Add-on option deleted successfully" });
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
}