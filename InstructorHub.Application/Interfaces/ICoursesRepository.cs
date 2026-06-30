using InstructorHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InstructorHub.Application.DTOs;

namespace InstructorHub.Infrastructure.Repositories
{
    public interface ICoursesRepository
    {
        #region The CRUD Operations
        // Create Operations
            // 
            Task AddAsync(Course courseData);
        // Delete Operations
            void Delete(Course course);
        // Update Operations
            Task UpdateAsync();
        // Read Operations
            Task<Course?> GetCourseByIdAsync(Guid courseId);
            Task<Course?> GetCourseByTitleAsync(string courseTitle, Guid userId);
            Task<List<Course>?> GetAllCoursesAsync();
            Task<List<Course>> GetCoursesByInstuctor();
        // Update Courses
            // courseId => the course i will update
            // instructorId => the id of the instructor who created the course OR have Update prevliges in this course
            Task<Course> UpdateCourseByCourseId(int courseId, int instructorId);
        //more later
        #endregion
        // SaveChanges
            Task SaveChangesAsync();

    }
}
