using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SIPSale.Application.Dtos.AddOns;
using SIPSale.Domain.Interfaces;

namespace SIPSale.WebAPI.Controllers;


[ApiController]
[Route("api/[controller]")]
public class AddOnsController : BaseController
{
    
    public AddOnsController(IMapper mapper, IUnitOfWork unitOfWork) : base(mapper, unitOfWork)
    {
        
    }
    
    [HttpGet("")]
    public async Task<IActionResult> GetAllAddOns()
    {
        try
        {
            var addOns = await _unitOfWork.AddOns.GetAll();
            if (addOns == null || !addOns.Any())
                return NotFound("No add-ons found");
            
            // If you want to map the add-ons to a specific DTO, you can do it here
            var addOnsWithName = addOns.Select(addOn => new AddOnResponse()
            {
               Id = addOn.Id,
                Name = addOn.Name,
                Description = addOn.Description,
                IsPackage = addOn.IsPackage,
                BasePrice = addOn.BasePrice,
                UpdatedBy = addOn.UpdatedBy,
                Type = addOn.Type,
                ImageUrl = addOn.ImageUrl,
                currencyId = addOn.CurrencyId ?? 0, 
                currencyName = addOn.CurrencyId == null 
                    ? "N/A" 
                  : (_unitOfWork.Currencies.GetById(addOn.CurrencyId.Value)?.Result?.Name ?? "N/A"), // Safely handle null result
                 UpdatedByName = _unitOfWork.Users.GetById(addOn.UpdatedBy.Value).Result.FullName,
                
            });

            return Ok(addOnsWithName);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }

    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetAddOnById(int id)
    {
        try
        {
            var addOn = await _unitOfWork.AddOns.GetById(id);
            if (addOn == null)
                return NotFound("Add-on not found");
            
            return Ok(addOn);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpPost("")]
    public async Task<IActionResult> CreateAddOn([FromBody] AddOnDto createAddOnRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");
        
        try
        {
            // Map the AddOn entity
            var addOnData = _mapper.Map<Domain.Entities.AddOn>(createAddOnRequest);
            
            // Add the new add-on to the database
            await _unitOfWork.AddOns.Add(addOnData);
            await _unitOfWork.CompleteAsync();
            
            return CreatedAtAction(nameof(GetAddOnById), new { id = addOnData.Id }, addOnData);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAddOn(int id, [FromBody] AddOnDto updateAddOnRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");
        
        try
        {
            var existingAddOn = await _unitOfWork.AddOns.GetById(id);
            if (existingAddOn == null)
                return NotFound("Add-on not found");
            
            // Map the updated data to the existing add-on
            _mapper.Map(updateAddOnRequest, existingAddOn);
            
            // Update the add-on in the database
            _unitOfWork.AddOns.Update(existingAddOn);
            await _unitOfWork.CompleteAsync();
            
            return Ok(existingAddOn); // Return 204 No Content on successful update
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchAddOn(int id, [FromBody] AddOnImageurl request)
    {
       try
        {
            var existingAddOn = await _unitOfWork.AddOns.GetById(id);
            if (existingAddOn == null)
                return NotFound("AddOn not found");

            existingAddOn.ImageUrl = request.ImageUrl;

            await _unitOfWork.AddOns.Update(existingAddOn);
            await _unitOfWork.CompleteAsync();
            return Ok(new { Message = "AddOn updated successfully", Status = existingAddOn.ImageUrl });
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAddOn(int id)
    {
        try
        {
            var addOnToDelete = await _unitOfWork.AddOns.GetById(id);
            if (addOnToDelete == null)
                return NotFound("Add-on not found");
            
            // Delete the add-on from the database
            await _unitOfWork.AddOns.Delete(addOnToDelete);
            await _unitOfWork.CompleteAsync();
            
            return NoContent(); // Return 204 No Content on successful deletion
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
}