using Domain.Common;
using WebApi.Responses;

public interface IAddressService
{
    Task<Response<string>> CreateAsync(AddressInsertDto dto);
    Task<Response<AddressGetDto>> GetByIdAsync(int id);
    Task<PagedResult<AddressGetDto>> GetUserAddressesAsync(string userId, PagedQuery pagedQuery);
    Task<PagedResult<AddressGetDto>> GetAllAsync(AddressFilterDto filterDto, PagedQuery pagedQuery);
    Task<Response<string>> UpdateAsync(int id, AddressUpdateDto dto);
    Task<Response<string>> DeleteAsync(int id);
}
