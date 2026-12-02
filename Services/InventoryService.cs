
using SmartStore.API.Interfaces;
using SmartStore.API.Models.DTOs;
using SmartStore.API.Models.Entities;

namespace SmartStore.API.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _repository;
        private readonly IStoreRepository _storeRepository;
        private readonly IProductRepository _productRepository;

        public InventoryService(
            IInventoryRepository repository,
            IStoreRepository storeRepository,
            IProductRepository productRepository)
        {
            _repository = repository;
            _storeRepository = storeRepository;
            _productRepository = productRepository;
        }

        public Task<List<Inventory>> GetAllAsync()
        {
            return _repository.GetAllAsync();
        }

        public Task<Inventory?> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid InventoryId.");

            return _repository.GetByIdAsync(id);
        }

        public Task<List<Inventory>> GetByStoreAsync(int storeId)
        {
            if (storeId <= 0)
                throw new ArgumentException("Invalid StoreId.");

            return _repository.GetByStoreAsync(storeId);
        }

        public Task<List<Inventory>> GetLowStockAsync(int? storeId)
        {
            if (storeId.HasValue && storeId.Value <= 0)
                throw new ArgumentException("Invalid StoreId.");

            return _repository.GetLowStockAsync(storeId);
        }

        public async Task AddAsync(InventoryCreateDto dto)
        {
            // 1. Basic validation
            if (dto.StoreId <= 0 || dto.ProductId <= 0)
                throw new ArgumentException(
                    "Valid StoreId and ProductId are required.");

            if (dto.Quantity < 0)
                throw new ArgumentException(
                    "Quantity cannot be negative.");

            if (dto.LowStockThreshold <= 0)
                throw new ArgumentException(
                    "Threshold must be greater than zero.");

            // 2. Check whether Store exists
            var store = await _storeRepository.GetByIdAsync(dto.StoreId);

            if (store == null)
                throw new KeyNotFoundException("Store not found.");

            // 3. Check whether Store is active
            if (!store.IsActive)
                throw new InvalidOperationException("Store is inactive.");

            // 4. Check whether Product exists
            var product = await _productRepository.GetByIdAsync(dto.ProductId);

            if (product == null)
                throw new KeyNotFoundException("Product not found.");

            // 5. Check whether Product is active
            if (!product.IsActive)
                throw new InvalidOperationException("Product is inactive.");

            // 6. Create Inventory
            var inventory = new Inventory
            {
                StoreId = dto.StoreId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                LowStockThreshold = dto.LowStockThreshold,
                UpdatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(inventory);
        }

        public async Task UpdateAsync(InventoryUpdateDto dto)
        {
            if (dto.InventoryId <= 0)
                throw new ArgumentException("Invalid InventoryId.");

            if (dto.Quantity < 0 || dto.LowStockThreshold <= 0)
                throw new ArgumentException("Invalid quantity or threshold.");

            var existing = await _repository.GetByIdAsync(dto.InventoryId);

            if (existing == null)
                throw new KeyNotFoundException("Inventory record not found.");

            existing.Quantity = dto.Quantity;
            existing.LowStockThreshold = dto.LowStockThreshold;

            await _repository.UpdateAsync(existing);
        }

        public async Task RestockAsync(InventoryRestockDto dto)
        {
            if (dto.InventoryId <= 0 || dto.QuantityToAdd <= 0)
                throw new ArgumentException(
                    "Invalid inventory ID or restock quantity.");

            var existing = await _repository.GetByIdAsync(dto.InventoryId);

            if (existing == null)
                throw new KeyNotFoundException("Inventory record not found.");

            await _repository.RestockAsync(
                dto.InventoryId,
                dto.QuantityToAdd);
        }

        public async Task<PagedResponseDto<InventoryPagedResult>>
            GetPagedAsync(InventorySearchDto dto)
        {
            if (dto.PageNumber < 1)
                throw new ArgumentException(
                    "Page number must be at least 1.");

            if (dto.PageSize < 1 || dto.PageSize > 100)
                throw new ArgumentException(
                    "Page size must be between 1 and 100.");

            var allowedSortColumns = new[]
            {
                "InventoryId", "StoreId", "ProductId",
                "Quantity", "LowStockThreshold", "UpdatedAt"
            };

            if (!allowedSortColumns.Contains(dto.SortBy))
                throw new ArgumentException("Invalid sort column.");

            if (string.IsNullOrWhiteSpace(dto.SortOrder) ||
                !new[] { "ASC", "DESC" }
                    .Contains(dto.SortOrder.ToUpper()))
            {
                throw new ArgumentException("Invalid sort order.");
            }

            dto.SortOrder = dto.SortOrder.ToUpper();

            var result = await _repository.GetPagedAsync(dto);

            return new PagedResponseDto<InventoryPagedResult>
            {
                Data = result.Data,
                TotalRecords = result.TotalRecords,
                PageNumber = dto.PageNumber,
                PageSize = dto.PageSize
            };
        }
    }
}
