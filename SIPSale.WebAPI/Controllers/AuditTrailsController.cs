using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SIPSale.Application.Dtos.AuditTrail;
using SIPSale.Domain.Interfaces;

namespace SIPSale.WebAPI.Controllers;


[ApiController]
[Route("api/[controller]")]
public class AuditTrailsController : BaseController
{
    
    public AuditTrailsController(IMapper mapper, IUnitOfWork unitOfWork) : base(mapper, unitOfWork)
    {
    }

    // Add methods for handling audit trail operations here
    // For example, you might have methods like GetAuditTrails, CreateAuditTrail, etc.
    
    [HttpGet]
    public async Task<IActionResult> GetAuditTrails()
    {
        try
        {
            var auditTrails = await _unitOfWork.AuditTrails.GetAll();
            return Ok(auditTrails);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
    
    [HttpPost("")]
    public async Task<IActionResult> CreateAddOn([FromBody] AuditTrailDto createAuditTrailRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");
        
        try
        {
            // Map the AddOn entity
            var auditData = _mapper.Map<Domain.Entities.AuditTrail>(createAuditTrailRequest);
            
            // Add the new add-on to the database
            await _unitOfWork.AuditTrails.Add(auditData);
            await _unitOfWork.CompleteAsync();
            
            return Ok(new { Message = "Audit trail created successfully", Data = auditData });
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
}