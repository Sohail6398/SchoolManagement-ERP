using SchoolManagementSystem.Core.ApplicationUser;

namespace SchoolManagementSystem.Core.Entities.SchoolEntities
{
    public class Principal: BaseEntity
    {
        public Guid PrincipalId { get; set; }
        public string EmployeeCode { get; set; }
        public string UserId { get; set; }
        public AppUser User { get; set; }
        public DateTime JoiningDate { get; set; }
    }
}
