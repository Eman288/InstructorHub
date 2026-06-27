using InstructorHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstructorHub.Infrastructure.Repositories
{
    public interface IUsersRepository
    {
        Task<User?> GetUserByIdAsync(Guid id);
    }
}
