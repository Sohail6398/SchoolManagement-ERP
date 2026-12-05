using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using SchoolManagementSystem.Core.Entities;
using SchoolManagementSystem.Core.Entities.SchoolEntities;
using SchoolManagementSystem.Core.Entities.StudentsEntities;
using SchoolManagementSystem.Core.Entities.TeacherEntities;


namespace SchoolManagementSystem.Core.ApplicationUser
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
        public string Address { get; set; }
        public string Gender { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string AadharNumber { get; set; }
        public string FatherName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool IsActive { get; set; }
        public string ? RefreshToken { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public DateTime? RefreshTokenExpireTime { get; set; }
        // Navigation
        public Students Student { get; set; }
        public Teacher Teacher { get; set; }
        public Staff Staff { get; set; }

    }
}
