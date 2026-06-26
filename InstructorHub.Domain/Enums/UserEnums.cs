using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstructorHub.Domain.Enums
{
    public class UserEnums
    {
        // The Roles of the Instructors in the Project
        public enum UserRoles
        {
            [Description("The Student")]
            Student = 0,

            [Description("The Instructor")]
            Instructor = 1,

            [Description("The TA")]
            TeachingAssistent = 2,
          
            [Description("The Admin")]
            Admin = -1
        }
    }
}
