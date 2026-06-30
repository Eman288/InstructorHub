using InstructorHub.Domain.Entities;
using InstructorHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstructorHub.Application.DTOs
{
   public class CreateCourseInstructorDto
    {
        public Guid CourseId { get; set; }
        public Guid UserId { get; set; }
        public required Course Course { get; set; }
        public required User Instructor { get; set; }
        public UserEnums.UserRoles UserRole { get; set; }
    }

    public class DataCourseInstructorDto
    {
        public Guid CourseId { get; set; }
        public Guid UserId { get; set; }
        public int UserRole { get; set; }
    }

    public class ReponseCourseInstructorData
    {
        public CourseInstructor? CourseInstructor { get; set; }
        public required ResponseData ResponseData { get; set; }
    }

    
}
