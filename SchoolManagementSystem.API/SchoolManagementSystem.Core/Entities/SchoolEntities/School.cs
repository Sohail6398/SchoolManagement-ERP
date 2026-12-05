using SchoolManagementSystem.Core.ApplicationUser;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem.Core.Entities.SchoolEntities
{
    public class School
    {
        [Key]
        public Guid SchoolId { get; set; }
        public string SchoolName { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string PhoneNumber { get; set; }
        public string? FaxNumber { get; set; }
        public string AlternatePhoneNumber { get; set; }
        public string Email { get; set; }
        public string SchoolType { get; set; } // e.g., Public, Private, Charter
        public string SchoolNumber { get; set; }
        public string RegistrationNumber { get; set; }
        public string EducationBoard { get; set; } // e.g., Board affiliation
        public string SchoolLogoUrl { get; set; }
        public string SchoolCategory { get; set; } // e.g., Primary, Secondary, Higher Secondary
        public bool IsApproved { get; set; }
        public bool IsEmailConfirmed { get; set; }
        public DateTime EstablishedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? AprovedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? AprovedById { get; set; }
        public AppUser? AprovedBy { get; set; }
        public string? UpdatedById { get; set; }
        public AppUser? UpdatedBy { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsSchoolAdminCreated { get; set; } = false;
        public string GSTNumber { get; set; }
        public string PANNumber { get; set; }
        public ICollection<AppUser> Users { get; set; }
        public ICollection<SchoolDocuments> SchoolDocuments { get; set; }
        public ICollection<SchoolAdminInvitations> SchoolAdminInvitations{ get; set; } = new List<SchoolAdminInvitations>();
    }
}
