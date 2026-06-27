using InstructorHub.Domain.Entities;
using InstructorHub.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InstructorHub.Application.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace InstructorHub.Infrastructure.Repositories
{
    public class CoursesRepository : ICoursesRepository
    {
        private ApplicationDbContext _db;

        public CoursesRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        #region The CRUD Operations
            public async Task AddAsync(Course courseData)
            {
                await _db.Courses.AddAsync(courseData);
            }

            public async Task DeleteAsync()
            {
                throw new NotImplementedException();
            }

            public async Task UpdateAsync()
            {
                throw new NotImplementedException();
            }

            public async Task<Course?> GetCourseByTitleAsync(string courseTitle, Guid userId)
            {
                return await _db.Courses.FirstOrDefaultAsync(c => c.Title == courseTitle && c.InstructorId == userId);
            }

        Task<List<Course>> ICoursesRepository.GetAllCourses()
            {
                throw new NotImplementedException();
            }

            Task<List<Course>> ICoursesRepository.GetCoursesByInstuctor()
            {
                throw new NotImplementedException();
            }

            Task<Course> ICoursesRepository.UpdateCourseByCourseId(int courseId, int instructorId)
            {
                throw new NotImplementedException();
            }
        #endregion
        // Save Changes
            public async Task SaveChangesAsync()
            {
                await _db.SaveChangesAsync();
            }
    }
}
