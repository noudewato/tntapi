using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SIPSale.Application.Dtos.Currency;
using SIPSale.Domain.Entities;
using SIPSale.Domain.Interfaces;

namespace SIPSale.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CurrenciesController : BaseController
{
    
    public CurrenciesController(IMapper mapper, IUnitOfWork unitOfWork) : base(mapper, unitOfWork)
    {
        
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var currencies = await _unitOfWork.Currencies.GetAll();
            if (currencies == null || !currencies.Any())
            {
                return NotFound("No currencies found.");
            }

            var currencyWithUserName = currencies.Select(c => new CurrencyResponse()
            {
                Id = c.Id,
                Name = c.Name,
                Code = c.Code,
                Symbol = c.Symbol,
                IsBaseCurrency = c.IsBaseCurrency,
                ExchangeRateToBase = c.ExchangeRateToBase,
                CreatedAt = c.CreatedAt,
                UpdatedBy = c.UpdatedBy,
                updatedByName = _unitOfWork.Users.GetById(c.UpdatedBy)?.Result.FullName ?? "Unknown"
            });
            return Ok(currencyWithUserName);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCurrencyById(int id)
    {
        try
        {
            var user = await _unitOfWork.Currencies.GetById(id);
            if (user == null)
                return NotFound("Currency not found");
            
            return Ok(user);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpPost("")]
    public async Task<IActionResult> CreateUser([FromBody] CurrencyDto currencyRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");
        
        try
        {
            // Map the User entity
            var createdUser = _mapper.Map<Domain.Entities.Currency>(currencyRequest);
            await _unitOfWork.Currencies.Add(createdUser);
            
            await _unitOfWork.CompleteAsync();
            
            // Map the created user back to DTO
            var createdUserResponse = _mapper.Map<CurrencyResponse>(createdUser);
            return CreatedAtAction(nameof(GetCurrencyById), new { id = createdUserResponse.Id }, createdUserResponse);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCurrency(int id, [FromBody] CurrencyDto updateCurrencyRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");
        
        try
        {
            var existingUser = await _unitOfWork.Currencies.GetById(id);
            if (existingUser == null)
                return NotFound("Currency not found");
            
            
            // Map the updated properties
            _mapper.Map(updateCurrencyRequest, existingUser);
            
            await _unitOfWork.Currencies.Update(existingUser);
            await _unitOfWork.CompleteAsync();
            
            return Ok(existingUser);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCurrency(int id)
    {
        try
        {
            var existingUser = await _unitOfWork.Currencies.GetById(id);
            if (existingUser == null)
                return NotFound("Currency not found");
            
            await _unitOfWork.Currencies.Delete(existingUser);
            await _unitOfWork.CompleteAsync();
            
            return NoContent(); // 204 No Content
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
   
}