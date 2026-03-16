using Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;


[Route("api/[controller]")]
[ApiController]
public class AddressController(IAddressService addressService) : ControllerBase
{
    [HttpPost]
    [Authorize]
    public async Task<Response<string>> AddAsync(AddressInsertDto dto)
        => await addressService.CreateAsync(dto);

    [HttpPut("{addressId}")]
    [Authorize]
    public async Task<Response<string>> UpdateAsync(int addressId, AddressUpdateDto dto)
        => await addressService.UpdateAsync(addressId, dto);

    [HttpDelete("{addressId}")]
    [Authorize]
    public async Task<Response<string>> DeleteAsync(int addressId)
        => await addressService.DeleteAsync(addressId);

    [HttpGet]
    [Authorize]
    public async Task<PagedResult<AddressGetDto>> Get([FromQuery] AddressFilterDto filter, [FromQuery] PagedQuery pagedQuery)
        => await addressService.GetAllAsync(filter, pagedQuery);

    [HttpGet("{addressId}")]
    [Authorize]
    public async Task<Response<AddressGetDto>> GetById(int addressId)
        => await addressService.GetByIdAsync(addressId);

    [HttpGet("user/{userId}")]
    [Authorize]
    public async Task<PagedResult<AddressGetDto>> GetUserAddresses(string userId, [FromQuery] PagedQuery pagedQuery)
        => await addressService.GetUserAddressesAsync(userId, pagedQuery);
}
