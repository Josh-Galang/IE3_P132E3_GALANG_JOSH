using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IE3_P1.DTO.Subjects;
using IE3_P1.Repositories;

namespace IE3_P1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubjectsController : ControllerBase
    {
        private readonly ISubjectsRepository _repository;

        public SubjectsController(ISubjectsRepository repository)
        {
            _repository = repository;
        }

        // GET: api/subjects
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SubjectResponse>>> GetSubjects()
        {
            return Ok(await _repository.GetAllAsync());
        }

        // POST: api/subjects
        [HttpPost]
        public async Task<ActionResult<CreateSubjectResponse>> CreateSubject([FromBody] CreateSubjectRequest request)
        {
            var created = await _repository.CreateAsync(request);
            return CreatedAtAction(nameof(GetSubjectById), new { id = created.Id }, created);
        }

        // GET: api/subjects/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<SubjectResponse>> GetSubjectById(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null) return NotFound(new { error = "Subject not found." });
            return Ok(item);
        }

        // PUT: api/subjects/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateSubject(int id, [FromBody] UpdateSubjectRequest request)
        {
            try
            {
                await _repository.UpdateAsync(id, request);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { error = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { error = ex.Message }); }
        }

        // DELETE: api/subjects/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteSubject(int id)
        {
            try
            {
                await _repository.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { error = ex.Message }); }
            catch (DbUpdateException)
            {
                return Conflict(new { error = "This Subject is still referenced by other records and cannot be deleted." });
            }
        }
    }
}
