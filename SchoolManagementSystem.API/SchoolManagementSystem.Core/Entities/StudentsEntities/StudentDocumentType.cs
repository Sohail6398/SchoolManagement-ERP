using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.StudentsEntities
{
    public class StudentDocumentType:BaseEntity
    {
        [Key]
        public Guid StudentDocumentTypeId { get; set; }
        public string DocumentName { get; set; }
    }
}
