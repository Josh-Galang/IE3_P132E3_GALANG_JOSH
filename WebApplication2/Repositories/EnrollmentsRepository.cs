using Microsoft.EntityFrameworkCore;
using IE3_P1.Data;
using IE3_P1.DTO.Enrolments;

namespace IE3_P1.Repositories
{
    public class EnrollmentsRepository : IEnrollmentsRepository
    {
        private readonly SqliteDbContext _context;

        public EnrollmentsRepository(SqliteDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GetEnrollmentDetailDTO>> GetAllAsync()
        {
            return await _context.Enrollments.AsNoTracking().OrderBy(e => e.Id)
                .Select(e => new GetEnrollmentDetailDTO
                {
                    Id = e.Id, StudentId = e.StudentId, CourseId = e.CourseId, EnrollDate = e.EnrollDate
                })
                .ToListAsync();
        }

        public async Task<GetEnrollmentDetailDTO?> GetByIdAsync(int id)
        {
            var e = await _context.Enrollments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (e == null) return null;
            return new GetEnrollmentDetailDTO { Id = e.Id, StudentId = e.StudentId, CourseId = e.CourseId, EnrollDate = e.EnrollDate };
        }

        // The ONLY place a Student is created. Student + Enrollment (+ subject links) are saved in one SaveChanges,
        // which EF wraps in a single transaction: both are saved, or neither.
        public async Task<CreateEnrollmentResponse> CreateAsync(CreateEnrollmentRequest dto)
        {
            var course = await _context.Courses.FindAsync(dto.CourseId);
            if (course == null)
                throw new ArgumentException($"Course with Id {dto.CourseId} does not exist.");

            var student = new Student
            {
                Name = dto.Name.Trim(),
                Email = dto.Email.Trim(),
                Gender = dto.Gender,
                CourseId = dto.CourseId
            };

            var enrollment = new Enrollment
            {
                Student = student,
                CourseId = dto.CourseId,
                EnrollDate = dto.EnrollDate
            };

            // Link existing subjects only; unknown ids are ignored.
            var subjectIds = (dto.SubjectIds ?? new List<int>()).Distinct().ToList();
            if (subjectIds.Count > 0)
            {
                enrollment.Subjects = await _context.Subjects
                    .Where(s => subjectIds.Contains(s.Id))
                    .ToListAsync();
            }

            await _context.Enrollments.AddAsync(enrollment);
            await _context.SaveChangesAsync();

            return new CreateEnrollmentResponse
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId,
                CourseId = enrollment.CourseId,
                EnrollDate = enrollment.EnrollDate,
                Subjects = enrollment.Subjects
                    .Select(s => new CreateEnrollmentResponse.SubjectSummary { Id = s.Id, Name = s.Name })
                    .ToList(),
                Student = new CreateEnrollmentResponse.StudentDetails
                {
                    Id = student.Id,
                    Name = student.Name,
                    Email = student.Email,
                    Gender = student.Gender,
                    CourseId = student.CourseId
                },
                Course = new CreateEnrollmentResponse.CourseSummary
                {
                    Id = course.Id,
                    Name = course.Title
                }
            };
        }

        public async Task UpdateAsync(int id, UpdateEnrollmentRequest dto)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null) throw new KeyNotFoundException($"Enrollment with Id {id} not found.");

            if (dto.StudentId.HasValue && dto.StudentId.Value > 0 && dto.StudentId.Value != enrollment.StudentId)
            {
                if (!await _context.Students.AnyAsync(s => s.Id == dto.StudentId.Value))
                    throw new ArgumentException($"Student with Id {dto.StudentId.Value} does not exist.");
                enrollment.StudentId = dto.StudentId.Value;   // re-point to an EXISTING student; never creates one
            }

            if (dto.CourseId.HasValue && dto.CourseId.Value > 0 && dto.CourseId.Value != enrollment.CourseId)
            {
                if (!await _context.Courses.AnyAsync(c => c.Id == dto.CourseId.Value))
                    throw new ArgumentException($"Course with Id {dto.CourseId.Value} does not exist.");
                enrollment.CourseId = dto.CourseId.Value;
            }

            if (dto.EnrollDate.HasValue) enrollment.EnrollDate = dto.EnrollDate.Value;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null) throw new KeyNotFoundException($"Enrollment with Id {id} not found.");

            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
        }
    }
}
