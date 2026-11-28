using IE3_P1.DTO.Students;

namespace IE3_P1.Repositories
{
    // Intentionally no CreateAsync: a Student can only be created through an enrolment.
    public interface IStudentsRepository
    {
        Task<IEnumerable<StudentResponse>> GetAllAsync();
        Task<StudentResponse?> GetByIdAsync(int id);
        Task UpdateAsync(int id, UpdateStudentRequest dto);
        Task DeleteAsync(int id);
    }
}
