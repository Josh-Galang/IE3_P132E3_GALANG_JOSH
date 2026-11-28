using Microsoft.EntityFrameworkCore;
using IE3_P1.Data;
using IE3_P1.DTO.Students;

namespace IE3_P1.Repositories
{
    public class StudentsRepository : IStudentsRepository
    {
        private readonly SqliteDbContext _context;

        public StudentsRepository(SqliteDbContext context)
        {
            _context = context;
        }

        private static StudentResponse ToResponse(Student s) => new StudentResponse
        {
            Id = s.Id, Name = s.Name, Email = s.Email, Gender = s.Gender, CourseId = s.CourseId
        };

        public async Task<IEnumerable<StudentResponse>> GetAllAsync()
        {
            var students = await _context.Students.AsNoTracking().OrderBy(s => s.Id).ToListAsync();
            return students.Select(ToResponse).ToList();
        }

        public async Task<StudentResponse?> GetByIdAsync(int id)
        {
            var s = await _context.Students.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return s == null ? null : ToResponse(s);
        }

        public async Task UpdateAsync(int id, UpdateStudentRequest dto)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) throw new KeyNotFoundException($"Student with Id {id} not found.");

            if (!string.IsNullOrWhiteSpace(dto.Name)) student.Name = dto.Name;
            if (!string.IsNullOrWhiteSpace(dto.Email)) student.Email = dto.Email;
            if (dto.Gender.HasValue) student.Gender = dto.Gender.Value;

            // students.html sends 0 when the Course ID box is empty -> treat as "unchanged".
            if (dto.CourseId.HasValue && dto.CourseId.Value > 0 && dto.CourseId.Value != student.CourseId)
            {
                if (!await _context.Courses.AnyAsync(c => c.Id == dto.CourseId.Value))
                    throw new ArgumentException($"Course with Id {dto.CourseId.Value} does not exist.");
                student.CourseId = dto.CourseId.Value;
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) throw new KeyNotFoundException($"Student with Id {id} not found.");

            _context.Students.Remove(student);   // enrolments of this student are removed by cascade
            await _context.SaveChangesAsync();
        }
    }
}
