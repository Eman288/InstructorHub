using InstructorHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstructorHub.Application.DTOs
{
    public class CreateCourseDto
    {
        public string CourseTitle { get; set; } = "Unknown";
        public string CourseDescription { get; set; } = "";
    }

    public class ResponseCourseDto
    {
        public Guid? id { get; set; }
        public required string CourseTitle { get; set; }
        public required string CourseDescription { get; set; }
        public required ResponseData ReturnData { get; set; }
    }

    public class ResponseAllCoursesDto
    {
        public List<Course>? Courses { get; set; }

        public required ResponseData ResponseData { get; set; }
    }

    
}
