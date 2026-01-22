using RestApi.Models;

namespace RestApi.Repositories
{
    // Repository Implementation (In-Memory)
    // In production, this would use Entity Framework with real database
    public class ItemRepository : IItemRepository
    {
        private readonly List<Item> _items;
        private int _nextId;
        private readonly SemaphoreSlim _semaphore = new(1, 1);

        public ItemRepository()
        {
            // Seed initial data
            _items = new List<Item>
            {
                new Item
                {
                    Id = 1,
                    Name = "Laptop",
                    Description = "High-performance laptop for development",
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    UpdatedAt = DateTime.UtcNow.AddDays(-10),
                    IsActive = true
                },
                new Item
                {
                    Id = 2,
                    Name = "Mouse",
                    Description = "Wireless ergonomic mouse",
                    CreatedAt = DateTime.UtcNow.AddDays(-8),
                    UpdatedAt = DateTime.UtcNow.AddDays(-8),
                    IsActive = true
                },
                new Item
                {
                    Id = 3,
                    Name = "Keyboard",
                    Description = "Mechanical keyboard with RGB",
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    UpdatedAt = DateTime.UtcNow.AddDays(-5),
                    IsActive = true
                }
            };
            _nextId = 4;
        }

        public async Task<IEnumerable<Item>> GetAllAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                // Simulate async database call
                await Task.Delay(10);
                return _items.Where(i => i.IsActive).ToList();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<Item?> GetByIdAsync(int id)
        {
            await _semaphore.WaitAsync();
            try
            {
                await Task.Delay(10);
                return _items.FirstOrDefault(i => i.Id == id && i.IsActive);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<Item> CreateAsync(Item item)
        {
            await _semaphore.WaitAsync();
            try
            {
                item.Id = _nextId++;
                item.CreatedAt = DateTime.UtcNow;
                item.UpdatedAt = DateTime.UtcNow;
                item.IsActive = true;

                _items.Add(item);

                await Task.Delay(10);
                return item;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<Item?> UpdateAsync(int id, Item item)
        {
            await _semaphore.WaitAsync();
            try
            {
                var existingItem = _items.FirstOrDefault(i => i.Id == id && i.IsActive);
                if (existingItem == null)
                {
                    return null;
                }

                existingItem.Name = item.Name;
                existingItem.Description = item.Description;
                existingItem.UpdatedAt = DateTime.UtcNow;

                await Task.Delay(10);
                return existingItem;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await _semaphore.WaitAsync();
            try
            {
                var item = _items.FirstOrDefault(i => i.Id == id && i.IsActive);
                if (item == null)
                {
                    return false;
                }

                // Soft delete
                item.IsActive = false;
                item.UpdatedAt = DateTime.UtcNow;

                await Task.Delay(10);
                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            await _semaphore.WaitAsync();
            try
            {
                await Task.Delay(10);
                return _items.Any(i => i.Id == id && i.IsActive);
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }
}
