using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace InstructorHub.Domain.Entities
{
    public class Enrollment
    {
        public Guid EnrollmentId { get; set; }

        public DateTime EnrolledAt { get; set; } = DateTime.Now;

        // FK

        public Guid CourseId { get; set; }
        public required Course course { get; set; }

        public Guid StudentId { get; set; }
        public required User Studnet { get; set; }
    }
}
