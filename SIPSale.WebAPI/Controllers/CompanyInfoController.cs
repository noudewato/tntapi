using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SIPSale.Application.Dtos.CompanyInfo;
using SIPSale.Domain.Interfaces;

namespace SIPSale.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompanyInfoController : BaseController
{
    public CompanyInfoController(IMapper mapper, IUnitOfWork unitOfWork) : base(mapper, unitOfWork)
    {
    }
    
    [HttpGet("")]
    public async Task<IActionResult> GetAllCompanyInfo()
    {
        try
        {
            var companyInfo = await _unitOfWork.CompanyInfos.GetAll();
            var companyInfoDto = _mapper.Map<IEnumerable<CompanyInfoResponse>>(companyInfo);

            return Ok(companyInfoDto);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateCompanyInfo(CompanyInfoRequest createCompanyInfoRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");

        try
        {
            var newCompanyInfo = _mapper.Map<Domain.Entities.CompanyInfo>(createCompanyInfoRequest);

            await _unitOfWork.CompanyInfos.Add(newCompanyInfo);
            await _unitOfWork.CompleteAsync();

            return Ok("CompanyInfo created successfully");

        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error {e}");
        }
    }
    
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCompanyInfo(int id)
    {
        try
        {
            var companyInfo = await _unitOfWork.CompanyInfos.GetById(id);
            var companyInfoDto = _mapper.Map<CompanyInfoResponse>(companyInfo);

            return Ok(companyInfoDto);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCompanyInfo(short id, CompanyInfoUpdate updateCompanyInfoUpdate)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");

        try
        {
            var companyInfo = await _unitOfWork.CompanyInfos.GetById(id);

            if (companyInfo == null)
                return NotFound("CompanyInfo not found");
            
            var companyInfoUpdate = _mapper.Map<Domain.Entities.CompanyInfo>(updateCompanyInfoUpdate);

            await _unitOfWork.CompanyInfos.Update(companyInfoUpdate);
            await _unitOfWork.CompleteAsync();

            return Ok("Company Info Updated Successfully");

        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error {e}");
        }
    }
}