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
        public Guid CourseId;
        public Guid UserId;
        public required Course Course;
        public required User Instructor;
        public UserEnums.UserRoles UserRole;
    }

    public class DataCourseInstructorDto
    {
        public Guid CourseId;
        public Guid UserId;
        public int UserRole;
    }

    public class ReponseCourseInstructorData
    {
        public CourseInstructor? CourseInstructor;
        public required ResponseData ResponseData;
    }

    
}
