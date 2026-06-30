using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InstructorHub.Application.DTOs;

namespace InstructorHub.Application.Services
{
    public interface ICourseService
    {
        Task<ResponseCourseDto> CreateCourseAsync(CreateCourseDto CourseData);

        Task<ResponseData> DeleteCourseAsync(Guid courseId);

        Task<ResponseAllCoursesDto> GetAllCoursesAsync();
    }
}
