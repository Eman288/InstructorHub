using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstructorHub.Application.DTOs
{
    public class SystemDto
    {
    }

    public class ResponseData
    {
        public bool IsSuccess { get; set; } = false;
        public string Message { get; set; } = "";
    }
}
