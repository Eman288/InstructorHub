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
        public int Id { get; set; }
        public string FullName { get; set; } = "Unknown";
        public string? Email { get; set; } = null;
        public string? PasswordHash { get; set; } = null;
    }
}
