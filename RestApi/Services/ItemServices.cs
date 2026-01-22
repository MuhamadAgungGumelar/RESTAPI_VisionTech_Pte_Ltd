using RestApi.Models;
using RestApi.Repositories;

namespace RestApi.Services
{
    public class ItemService : IItemService
    {
        private readonly IItemRepository _repository;
        private readonly ILogger<ItemService> _logger;

        public ItemService(IItemRepository repository, ILogger<ItemService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<Item>> GetAllItemsAsync()
        {
            try
            {
                _logger.LogInformation("Fetching all items");
                var items = await _repository.GetAllAsync();
                _logger.LogInformation("Successfully fetched {Count} items", items.Count());
                return items;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all items");
                throw;
            }
        }

        public async Task<Item?> GetItemByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Fetching item with id {Id}", id);

                if (id <= 0)
                {
                    _logger.LogWarning("Invalid item id: {Id}", id);
                    return null;
                }

                var item = await _repository.GetByIdAsync(id);

                if (item == null)
                {
                    _logger.LogWarning("Item with id {Id} not found", id);
                }
                else
                {
                    _logger.LogInformation("Successfully fetched item with id {Id}", id);
                }

                return item;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching item with id {Id}", id);
                throw;
            }
        }

        public async Task<Item> CreateItemAsync(CreateItemDto dto)
        {
            try
            {
                _logger.LogInformation("Creating new item: {Name}", dto.Name);

                // Business validation
                if (string.IsNullOrWhiteSpace(dto.Name))
                {
                    throw new ArgumentException("Item name is required");
                }

                if (dto.Name.Length < 3)
                {
                    throw new ArgumentException("Item name must be at least 3 characters");
                }

                if (dto.Name.Length > 100)
                {
                    throw new ArgumentException("Item name must not exceed 100 characters");
                }

                var item = new Item
                {
                    Name = dto.Name.Trim(),
                    Description = dto.Description?.Trim()
                };

                var createdItem = await _repository.CreateAsync(item);
                _logger.LogInformation("Successfully created item with id {Id}", createdItem.Id);

                return createdItem;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating item");
                throw;
            }
        }

        public async Task<Item?> UpdateItemAsync(int id, UpdateItemDto dto)
        {
            try
            {
                _logger.LogInformation("Updating item with id {Id}", id);

                if (id <= 0)
                {
                    _logger.LogWarning("Invalid item id: {Id}", id);
                    return null;
                }

                // Business validation
                if (string.IsNullOrWhiteSpace(dto.Name))
                {
                    throw new ArgumentException("Item name is required");
                }

                if (dto.Name.Length < 3)
                {
                    throw new ArgumentException("Item name must be at least 3 characters");
                }

                if (dto.Name.Length > 100)
                {
                    throw new ArgumentException("Item name must not exceed 100 characters");
                }

                var existingItem = await _repository.GetByIdAsync(id);
                if (existingItem == null)
                {
                    _logger.LogWarning("Item with id {Id} not found", id);
                    return null;
                }

                var item = new Item
                {
                    Name = dto.Name.Trim(),
                    Description = dto.Description?.Trim()
                };

                var updatedItem = await _repository.UpdateAsync(id, item);

                if (updatedItem != null)
                {
                    _logger.LogInformation("Successfully updated item with id {Id}", id);
                }

                return updatedItem;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating item with id {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteItemAsync(int id)
        {
            try
            {
                _logger.LogInformation("Deleting item with id {Id}", id);

                if (id <= 0)
                {
                    _logger.LogWarning("Invalid item id: {Id}", id);
                    return false;
                }

                var exists = await _repository.ExistsAsync(id);
                if (!exists)
                {
                    _logger.LogWarning("Item with id {Id} not found", id);
                    return false;
                }

                var deleted = await _repository.DeleteAsync(id);

                if (deleted)
                {
                    _logger.LogInformation("Successfully deleted item with id {Id}", id);
                }

                return deleted;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting item with id {Id}", id);
                throw;
            }
        }
    }
}
