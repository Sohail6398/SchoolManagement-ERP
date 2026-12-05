using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.TeacherEntities
{
    public class TeacherDocuments:BaseEntity
    {
        [Key]
        public Guid DocumentsId { get; set; }
        public string FilePath { get; set; }
        public Guid DocumentTypeId { get; set; }
        public TeacherDocumentType DocumentType { get; set; }
        public Guid TeacherId { get; set; }
        public Teacher Teacher { get; set; }
    }
}
