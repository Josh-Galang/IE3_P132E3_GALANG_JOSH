using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IE3_P1.DTO.Enrolments;
using IE3_P1.Repositories;

namespace IE3_P1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentsRepository _repository;

        public EnrollmentsController(IEnrollmentsRepository repository)
        {
            _repository = repository;
        }

        // GET: api/enrollments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetEnrollmentDetailDTO>>> GetEnrollments()
        {
            return Ok(await _repository.GetAllAsync());
        }

        // POST: api/enrollments
        [HttpPost]
        public async Task<ActionResult<CreateEnrollmentResponse>> CreateEnrollment([FromBody] CreateEnrollmentRequest request)
        {
            try
            {
                var created = await _repository.CreateAsync(request);
                return CreatedAtAction(nameof(GetEnrollmentById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex) { return BadRequest(new { error = ex.Message }); }
        }

        // GET: api/enrollments/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GetEnrollmentDetailDTO>> GetEnrollmentById(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null) return NotFound(new { error = "Enrollment not found." });
            return Ok(item);
        }

        // PUT: api/enrollments/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEnrollment(int id, [FromBody] UpdateEnrollmentRequest request)
        {
            try
            {
                await _repository.UpdateAsync(id, request);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { error = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { error = ex.Message }); }
        }

        // DELETE: api/enrollments/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            try
            {
                await _repository.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { error = ex.Message }); }
            catch (DbUpdateException)
            {
                return Conflict(new { error = "This Enrollment is still referenced by other records and cannot be deleted." });
            }
        }
    }
}
