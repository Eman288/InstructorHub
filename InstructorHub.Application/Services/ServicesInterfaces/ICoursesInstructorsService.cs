using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InstructorHub.Application.DTOs;

namespace InstructorHub.Application.Services.ServicesInterfaces
{
    public interface ICoursesInstructorsService
    {
        Task<ReponseCourseInstructorData> CreateCourseInstructorAsync(CreateCourseInstructorDto createCourseInstructorDto);
    }
}
