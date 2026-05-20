using ItemLibrary.Models;
using ItemLibrary.Repos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ItemWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemController : ControllerBase
    {
        IItemRepository itemRepo;
        public ItemController(IItemRepository repository)
        {
            itemRepo = repository;
        }
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            List<Item> items = await itemRepo.GetAllItemsAsync();
            return Ok(items);
        }
        [HttpGet("{icode}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult> GetOne(string icode)
        {
            try
            {
                Item item = await itemRepo.GetItemAsync(icode);
                return Ok(item);
            }
            catch (ItemException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> Insert(Item item)
        {
            try
            {
                await itemRepo.AddItemAsync(item);
                return Created($"api/Item/{item.ItemCode}", item);
            }
            catch (ItemException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{icode}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> Update(string icode, Item item)
        {
            try
            {
                await itemRepo.UpdateItemAsync(icode, item);
                return Ok(item);
            }
            catch (ItemException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{icode}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> Delete(string icode)
        {
            try
            {
                await itemRepo.DeleteItemAsync(icode);
                return Ok();
            }
            catch (ItemException ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
