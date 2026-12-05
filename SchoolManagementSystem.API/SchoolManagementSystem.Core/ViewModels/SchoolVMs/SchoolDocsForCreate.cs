using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.ViewModels.SchoolVMs
{
    public class SchoolDocsForCreate
    {
        public string DocumentName { get; set; }
        public string DocumentType { get; set; }
        public IFormFile DocumentFile { get; set; }
    }
}
