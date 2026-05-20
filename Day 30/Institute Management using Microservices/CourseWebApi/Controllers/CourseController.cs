using CourseLibrary.Models;
using CourseLibrary.Repos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CourseWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase {
        ICourseRepository courseRepo;
        public CourseController(ICourseRepository courseRepository) {
            courseRepo = courseRepository;
        }
        [HttpGet]
        [ProducesResponseType(200)]
        public async Task<ActionResult> GetAll() {
            List<Course> courses = await courseRepo.GetAllCoursesAsync();
            return Ok(courses);
        }
        [HttpGet("{cid}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult> GetOne(string cid) {
            try {
                Course course = await courseRepo.GetCourseAsync(cid);
                return Ok(course);
            }
            catch (CourseException ex) {
                return NotFound(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> Insert(Course course) {
            try {
                await courseRepo.AddCourseAsync(course);
                HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5029/api/Batch/") };
                await client.PostAsJsonAsync("Course", new { CourseId = course.CourseId });
                return Created($"api/Course/{course.CourseId}", course);
            }
            catch (CourseException ex) {
                return BadRequest(ex.Message);
            }
        }
    }
}
