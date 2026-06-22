using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace InstructorHub.Domain.Entities
{
    public class Course
    {
        public int Id { get; set; }
        public string? Title { get; set; } = null;
        public string? Description { get; set; } = null;
        public int InstructorId { get; set; }
    }
}
