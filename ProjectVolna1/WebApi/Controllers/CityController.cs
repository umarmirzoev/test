using Domain.Common;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;



[Route("api/[controller]")]
[ApiController]
public class CityController(ICityService cityService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(CityInsertDto dto)
        => await cityService.CreateAsync(dto);

    [HttpDelete("{cityId}")]
    public async Task<Response<string>> DeleteAsync(int cityId)
        => await cityService.DeleteAsync(cityId);

}