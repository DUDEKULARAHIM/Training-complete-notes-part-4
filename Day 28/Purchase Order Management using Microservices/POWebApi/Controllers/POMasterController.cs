using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using POLibrary.Models;
using POLibrary.Repos;

namespace POWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class POMasterController : ControllerBase
    {
        IPOMasterRepository masterRepo;
        public POMasterController(IPOMasterRepository repository)
        {
            masterRepo = repository;
        }
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            List<POMaster> masters = await masterRepo.GetAllPOMastersAsync();
            return Ok(masters);
        }
        [HttpGet("ByPO/{pono}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult> GetOne(string pono)
        {
            try
            {
                POMaster master = await masterRepo.GetPOMasterAsync(pono);
                return Ok(master);
            }
            catch (POException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet("BySupl/{sno}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult> GetBySupl(string sno)
        {
            try
            {
                List<POMaster> masters = await masterRepo.GetPOMastersBySuplAsync(sno);
                return Ok(masters);
            }
            catch (POException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> Insert(POMaster master)
        {
            try
            {
                await masterRepo.AddPOMasterAsync(master);
                return Created($"api/POMaster/{master.PONo}", master);
            }
            catch (POException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{pono}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> Update(string pono, POMaster master)
        {
            try
            {
                await masterRepo.UpdatePOMasterAsync(pono, master);
                return Ok(master);
            }
            catch (POException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{pono}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> Delete(string pono)
        {
            try
            {
                await masterRepo.DeletePOMasterAsync(pono);
                return Ok();
            }
            catch (POException ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
