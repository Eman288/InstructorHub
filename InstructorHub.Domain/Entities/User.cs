using InstructorHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace InstructorHub.Domain.Entities
{
    public class User
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; } = "Unknown";
        public string? Email { get; set; } = null;
        public string? PasswordHash { get; set; } = null;
        public DateOnly Birthday { get; set; }

        public DateTime JoinDate { get; set; } = DateTime.Now;
        public DateTime? LastModified { get; set; }
        public string Image { get; set; } = "Default";
        public int Role { get; set; } = (int)UserEnums.UserRoles.Student; // 0 Student, 1 Instructor, -1 Admin

        // relationships
        // the instructor create more than one course. only create if the Role = 1
        public List<Course> Courses { get; set; } = new List<Course>();

        //navigation lists
        // courseInstructor relationship
        public List<CourseInstructor> CourseInstructors { get; set; } = new List<CourseInstructor>();

        // Enrollment relationship
        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        // Attendance relationship
        public List<Attendance> Attendances { get; set; } = new List<Attendance>();

    }
}
