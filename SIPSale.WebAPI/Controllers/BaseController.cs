using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SIPSale.Domain.Interfaces;

namespace SIPSale.WebAPI.Controllers;

public class BaseController : ControllerBase
{
    protected readonly IUnitOfWork _unitOfWork;
    protected readonly IMapper _mapper;

    public BaseController(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }
}