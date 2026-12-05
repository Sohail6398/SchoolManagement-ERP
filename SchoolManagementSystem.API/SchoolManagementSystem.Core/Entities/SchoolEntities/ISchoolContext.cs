using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.SchoolEntities
{
    public interface ISchoolContext
    {
        Guid SchoolId { get; set; }
    }
}
