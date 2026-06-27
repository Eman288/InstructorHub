using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstructorHub.Application.DTOs
{
    public class CreateCourseDto
    {
        public string CourseTitle = "Unknown";
        public string CourseDescription = "";
    }

    public class ResponseCourseDto
    {
        public Guid? id;
        public required string CourseTitle;
        public required string CourseDescription;
        public required ResponseData ReturnData;
    }

    
}
