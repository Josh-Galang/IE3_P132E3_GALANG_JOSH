using System.ComponentModel.DataAnnotations;
using IE3_P1.Data;

namespace IE3_P1.DTO.Enrolments
{
    public class CreateEnrollmentRequest
    {
        // No StudentId: on create the student does not exist yet; the enrolment creates it.
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = default!;

        [Required]
        [EmailAddress]
        [StringLength(200)]
        public string Email { get; set; } = default!;

        public Gender Gender { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required]
        public DateTime EnrollDate { get; set; }

        /// <summary>Existing Subject ids to add to the enrolled student. Optional.</summary>
        public List<int> SubjectIds { get; set; } = new List<int>();
    }
}
