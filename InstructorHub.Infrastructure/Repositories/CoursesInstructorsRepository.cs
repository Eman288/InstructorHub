using InstructorHub.Application.DTOs;
using InstructorHub.Application.Interfaces;
using InstructorHub.Domain.Entities;
using InstructorHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace InstructorHub.Infrastructure.Repositories
{
    public class CoursesInstructorsRepository : ICoursesInstructorsRepository
    {
        private readonly ApplicationDbContext _db;

        public CoursesInstructorsRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        #region CRUD Operations
        public async Task AddCourseInstructorAsync(CourseInstructor courseInstructor)
        {
            await _db.CourseInstructors.AddAsync(courseInstructor);
        }

        // read op
        public async Task<CourseInstructor?> GetCourseInstructorIdAsync(DataCourseInstructorDto dataCourseInstructorDto)
        {
            var courseInsturctor = await _db.CourseInstructors.FirstOrDefaultAsync(
                ci => ci.InstructorId == dataCourseInstructorDto.UserId && ci.CourseId == dataCourseInstructorDto.CourseId && ci.CourseRole == dataCourseInstructorDto.UserRole);
            return courseInsturctor == null ? null : courseInsturctor;
        }
        #endregion
    }
}
