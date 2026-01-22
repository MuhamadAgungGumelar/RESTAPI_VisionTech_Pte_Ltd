using RestApi.Models;

namespace RestApi.Services
{
    public interface IItemService
    {
        Task<IEnumerable<Item>> GetAllItemsAsync();
        Task<Item?> GetItemByIdAsync(int id);
        Task<Item> CreateItemAsync(CreateItemDto dto);
        Task<Item?> UpdateItemAsync(int id, UpdateItemDto dto);
        Task<bool> DeleteItemAsync(int id);
    }
}
