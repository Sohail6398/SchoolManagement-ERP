using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.SchoolEntities
{
    public class SchoolDocuments
    {
        [Key]
        public Guid SchoolDocumentsId { get; set; }
        public string DocumentName { get; set; }
        public string DocumentType { get; set; }
        public string DocumentUrl { get; set; }
        public DateTime UploadedDate { get; set; }
        public Guid SchoolId { get; set; }
        public School School { get; set; }
    }
}
