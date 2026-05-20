using BatchLibrary.Models;
using BatchLibrary.Repos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BatchWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BatchController : ControllerBase {
        IBatchRepository batchRepo;
        public BatchController(IBatchRepository batchRepository) {
            batchRepo = batchRepository;
        }
        [HttpGet]
        [ProducesResponseType(200)]
        public async Task<ActionResult> GetAll() {
            List<Batch> batches = await batchRepo.GetAllBatchesAsync();
            return Ok(batches);
        }
        [HttpGet("ByBatch/{bcode}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult> GetOne(string bcode) {
            try {
                Batch batch = await batchRepo.GetBatchAsync(bcode);
                return Ok(batch);
            }
            catch (BatchException ex) {
                return NotFound(ex.Message);
            }
        }
        [HttpGet("ByCourse/{cid}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult> GetByCourse(string cid) {
            try {
                List<Batch> batches = await batchRepo.GetBatchesByCourseAsync(cid);
                return Ok(batches);
            }
            catch (BatchException ex) {
                return NotFound(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> Insert(Batch batch) {
            try {
                await batchRepo.AddBatchAsync(batch);
                HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5117/api/Student/") };
                await client.PostAsJsonAsync("Batch", new { BatchId = batch.BatchId });
                return Created($"api/Batch/{batch.BatchId}", batch);
            }
            catch (BatchException ex) {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Course")]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> InsertCourse(Course course) {
            try {
                await batchRepo.AddCourseAsync(course);
                return Created();
            }
            catch (BatchException ex) {
                return BadRequest(ex.Message);
            }
        }
    }
}
