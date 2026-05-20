using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentLibrary.Models;
using StudentLibrary.Repos;

namespace StudentWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase {
        IStudentRepository studentRepo;
        public StudentController(IStudentRepository studentRepository) {
            studentRepo = studentRepository;
        }
        [HttpGet]
        [ProducesResponseType(200)]
        public async Task<ActionResult> GetAll() {
            List<Student> students = await studentRepo.GetAllStudentsAsync();
            return Ok(students);
        }
        [HttpGet("ByStudent/{rno}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult> GetOne(int rno) {
            try {
                Student student = await studentRepo.GetStudentAsync(rno);
                return Ok(student);
            }
            catch (StudentException ex) {
                return NotFound(ex.Message);
            }
        }
        [HttpGet("ByBatch/{bcode}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult> GetByBatch(string bcode) {
            try {
                List<Student> students = await studentRepo.GetStudentsByBatchAsync(bcode);
                return Ok(students);
            }
            catch (StudentException ex) {
                return NotFound(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> Insert(Student student) {
            try {
                await studentRepo.AddStudentAsync(student);
                return Created($"api/Student/{student.RollNo}", student);
            }
            catch (StudentException ex) {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Batch")]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> InsertBatch(Batch batch) {
            try { 
                await studentRepo.AddBatchAsync(batch);
                return Created();
            }
            catch (StudentException ex) {
                return BadRequest(ex.Message);
            }
        }
    }
}
