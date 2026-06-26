using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstructorHub.Domain.Entities
{
    public class Session
    {
        public Guid SessionId { get; set; }
        public string Topic { get; set; } = "Unknown";
        public string Description { get; set; } = "";
        public DateTime CreatedDate { get; set; }

        // FK
        public Guid CourseId { get; set; }
        public required Course Course { get; set; }


        //navigation lists

        // Attendance relationship
        public List<Attendance> Attendances { get; set; } = new List<Attendance>();


    }
}
