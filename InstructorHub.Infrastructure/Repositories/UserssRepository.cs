using InstructorHub.Domain.Entities;
using InstructorHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstructorHub.Infrastructure.Repositories
{
    public class UserssRepository : IUsersRepository
    {
        private readonly ApplicationDbContext _db;
        public UserssRepository(ApplicationDbContext db) 
        {
            _db = db;
        }

        public async Task<User?> GetUserByIdAsync(Guid userId)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.UserId == userId);  
        }
    }
}
