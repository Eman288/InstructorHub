using InstructorHub.Application.DTOs;
using InstructorHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstructorHub.Application.Interfaces
{
    public interface ICoursesInstructorsRepository
    {
        #region CRUD Operations

        Task AddCourseInstructorAsync(CourseInstructor courseInstructor);
        Task<CourseInstructor?> GetCourseInstructorIdAsync(DataCourseInstructorDto dataCourseInstructorDto);
        #endregion
    }
}
