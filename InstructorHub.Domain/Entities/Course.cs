using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace InstructorHub.Domain.Entities
{
    public class Course
    {
        public Guid CourseId { get; set; }
        public string? Title { get; set; } = null;
        public string? Description { get; set; } = null;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // relationships
        // the User create more than one course. only create if the Role = 2 as he/she must be a Instructor
        public Guid InstructorId { get; set; } // createdby
        public required User Instructor { get; set; }

        //navigation lists

        // courseInstructor relationship
        public List<CourseInstructor> CourseInstructors  { get; set; } = new List<CourseInstructor>();

        // Enrollment relationship
        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        // Session relationship
        public List<Session> Sessions { get; set; } = new List<Session>();
    }
}
