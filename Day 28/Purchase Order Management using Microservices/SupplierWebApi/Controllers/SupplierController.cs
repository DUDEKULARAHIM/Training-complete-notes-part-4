using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SupplierLibrary.Models;
using SupplierLibrary.Repos;

namespace SupplierWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierController : ControllerBase
    {
        ISupplierRepository suplRepo;
        public SupplierController(ISupplierRepository repository)
        {
            suplRepo = repository;
        }
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            List<Supplier> suppliers = await suplRepo.GetAllSuppliersAsync();
            return Ok(suppliers);
        }
        [HttpGet("{sno}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult> GetOne(string sno)
        {
            try
            {
                Supplier supplier = await suplRepo.GetSupplierAsync(sno);
                return Ok(supplier);
            }
            catch (SupplierException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> Insert(Supplier supplier)
        {
            try
            {
                await suplRepo.AddSupplierAsync(supplier);
                return Created($"api/Supplier/{supplier.SuplNo}", supplier);
            }
            catch (SupplierException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{sno}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> Update(string sno, Supplier supplier)
        {
            try
            {
                await suplRepo.UpdateSupplierAsync(sno, supplier);
                return Ok(supplier);
            }
            catch (SupplierException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{sno}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> Delete(string sno)
        {
            try
            {
                await suplRepo.DeleteSupplierAsync(sno);
                return Ok();
            }
            catch (SupplierException ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
