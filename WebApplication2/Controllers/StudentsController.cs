using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IE3_P1.DTO.Students;
using IE3_P1.Repositories;

namespace IE3_P1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentsRepository _repository;

        public StudentsController(IStudentsRepository repository)
        {
            _repository = repository;
        }

        // GET: api/students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentResponse>>> GetStudents()
        {
            return Ok(await _repository.GetAllAsync());
        }

        // GET: api/students/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<StudentResponse>> GetStudentById(int id)
        {
            var student = await _repository.GetByIdAsync(id);
            if (student == null) return NotFound(new { error = "Student not found." });
            return Ok(student);
        }

        // POST: api/students  -> NEVER creates a student. Students can only be created via POST /api/enrollments.
        // (Answers 405 with a readable message so students.html shows why instead of a bare status code.)
        [HttpPost]
        public IActionResult CreateStudentNotAllowed()
        {
            Response.Headers.Allow = "GET, PUT, DELETE";
            return StatusCode(StatusCodes.Status405MethodNotAllowed, new
            {
                error = "Students cannot be created here. Create the student by adding an enrolment (Enrolment page)."
            });
        }

        // PUT: api/students/{id}  (edit an existing student only)
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] UpdateStudentRequest request)
        {
            try
            {
                await _repository.UpdateAsync(id, request);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { error = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { error = ex.Message }); }
        }

        // DELETE: api/students/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            try
            {
                await _repository.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { error = ex.Message }); }
            catch (DbUpdateException)
            {
                return Conflict(new { error = "This student is still referenced by other records and cannot be deleted." });
            }
        }
    }
}
