using SmartStore.API.Models.DTOs;

namespace SmartStore.API.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductResponseDto>> GetAllAsync();

        Task<ProductResponseDto?> GetByIdAsync(int id);

        Task AddAsync(ProductCreateDto dto);

        Task UpdateAsync(ProductUpdateDto dto);

        Task DeactivateAsync(int id);
    }
}