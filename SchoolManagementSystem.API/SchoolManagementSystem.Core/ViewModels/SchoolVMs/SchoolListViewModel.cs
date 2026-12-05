using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.ViewModels.SchoolVMs
{
    public class SchoolListViewModel
    {
        public Guid SchoolId { get; set; }
        public string SchoolName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string AlternatePhoneNumber { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string SchoolType { get; set; } // Public, Private, Charter
        public string SchoolCategory { get; set; } // Primary, Secondary, Higher Secondary
        public string EducationBoard { get; set; }
        public string RegistrationNumber { get; set; }
        public string SchoolNumber { get; set; }
        public string GSTNumber { get; set; }
        public string PANNumber { get; set; }
        public string SchoolLogoUrl { get; set; }
        public bool IsApproved { get; set; }
        public bool IsEmailConfirmed { get; set; }
        public bool IsActive { get; set; }
        public bool IsSchoolAdminCreated { get; set; }
        public DateTime EstablishedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
