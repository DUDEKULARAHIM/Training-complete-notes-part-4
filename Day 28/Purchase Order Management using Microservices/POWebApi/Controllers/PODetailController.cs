using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using POLibrary.Models;
using POLibrary.Repos;

namespace POWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PODetailController : ControllerBase
    {
        IPODetailRepository detailRepo;
        public PODetailController(IPODetailRepository repository)
        {
            detailRepo = repository;
        }
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            List<PODetail> details = await detailRepo.GetAllPODetailsAsync();
            return Ok(details);
        }
        [HttpGet("{pono}/{icode}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult> GetOne(string pono, string icode)
        {
            try
            {
                PODetail detail = await detailRepo.GetPODetailAsync(pono, icode);
                return Ok(detail);
            }
            catch (POException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet("ByPO/{pono}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult> GetByPO(string pono)
        {
            try
            {
                List<PODetail> details = await detailRepo.GetPODetailsByPOAsync(pono);
                return Ok(details);
            }
            catch (POException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet("ByItem/{icode}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult> GetByItem(string icode)
        {
            try
            {
                List<PODetail> details = await detailRepo.GetPODetailsByItemAsync(icode);
                return Ok(details);
            }
            catch (POException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> Insert(PODetail detail)
        {
            try
            {
                await detailRepo.AddPODetailAsync(detail);
                return Created($"api/PODetail/{detail.PONo}/{detail.ItemCode}", detail);
            }
            catch (POException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{pono}/{icode}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> Update(string pono, string icode, PODetail detail)
        {
            try
            {
                await detailRepo.UpdatePODetailAsync(pono, icode, detail);
                return Ok(detail);
            }
            catch (POException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{pono}/{icode}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> Delete(string pono, string icode)
        {
            try
            {
                await detailRepo.DeletePODetailAsync(pono, icode);
                return Ok();
            }
            catch (POException ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
