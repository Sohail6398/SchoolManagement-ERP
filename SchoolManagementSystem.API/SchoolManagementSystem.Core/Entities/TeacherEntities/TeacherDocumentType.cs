using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.TeacherEntities
{
    public class TeacherDocumentType:BaseEntity
    {
        [Key]
        public Guid DocumetTypeId { get; set; }
        public string DocumentName { get; set; }
    }
}
