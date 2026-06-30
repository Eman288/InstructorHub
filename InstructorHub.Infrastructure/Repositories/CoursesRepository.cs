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

            public void Delete(Course course)
            {   
                _db.Courses.Remove(course);
            }

            public async Task UpdateAsync()
            {
                throw new NotImplementedException();
            }

            public async Task<Course?> GetCourseByIdAsync(Guid courseId)
            {
                var course = await _db.Courses.Where(c => c.CourseId == courseId).FirstOrDefaultAsync();
                return course == null ? null : course;            
            }

            public async Task<Course?> GetCourseByTitleAsync(string courseTitle, Guid userId)
            {
                var course = await _db.Courses.Where(c => c.Title == courseTitle && c.InstructorId == userId).FirstOrDefaultAsync();
                return course == null ? null : course;
            }

            public async Task<List<Course>?> GetAllCoursesAsync()
            {
                var courses = await _db.Courses.ToListAsync();
                return courses;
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
