using SchoolManagementSystem.Core.ApplicationUser;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.StudentsEntities
{
    public class StudentDocuments: BaseEntity
    {
        [Key]
        public Guid DocumentId { get; set; }
        public Guid StudentId { get; set; }
        public Students Student { get; set; }
        public Guid StudentDocumentTypeId { get; set; }
        public StudentDocumentType StudentDocumentType { get; set; }
        public string DocumentPath { get; set; }
        public bool IsVerified { get; set; }
        public string VerifiedById { get; set; }
        public AppUser VerifiedBy { get; set; }
    }
}
