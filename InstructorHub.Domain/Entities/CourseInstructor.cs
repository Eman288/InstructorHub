using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InstructorHub.Domain.Enums;
namespace InstructorHub.Domain.Entities
{
    public class CourseInstructor
    {
        public Guid CourseInstructorId { get; set; }

        // FK
        public Guid CourseId { get; set; }
        public required Course Course { get; set; }

        public Guid InstructorId { get; set; }
        public required User Instructor { get; set; }

        public int CourseRole { get; set; } = (int)UserEnums.UserRoles.TeachingAssistent; // the default value 
        public DateTime JoinDate { get; set; } = DateTime.Now;
    }
}
