using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstructorHub.Domain.Entities
{
    public class Attendance
    {
        public Guid AttendanceId { get; set; }
        public DateTime MarkedAt { get; set; }
        public bool State = false;

        // FK
        public Guid SessionId { get; set; }
        public required Session Session { get; set; }

        public Guid StudentId { get; set; }
        public required User Student { get; set; }


    }
}
