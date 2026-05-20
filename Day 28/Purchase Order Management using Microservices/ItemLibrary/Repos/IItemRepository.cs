using System;
using System.Collections.Generic;
using System.Text;
using ItemLibrary.Models;

namespace ItemLibrary.Repos
{
    public interface IItemRepository
    {
        Task AddItemAsync(Item item);
        Task UpdateItemAsync(string icode, Item item);
        Task DeleteItemAsync(string icode);
        Task<List<Item>> GetAllItemsAsync();
        Task<Item> GetItemAsync(string icode);
    }
}
