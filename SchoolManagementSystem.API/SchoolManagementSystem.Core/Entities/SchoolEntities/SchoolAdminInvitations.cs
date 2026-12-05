using SchoolManagementSystem.Core.ApplicationUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.SchoolEntities
{
    public class SchoolAdminInvitations
    {
        public Guid Id { get; set; }
        public Guid SchoolId { get; set; }
        public string TokenHash { get; set; } // Hashed token for invitation
        public DateTime ExpiresAt { get; set; } // Expiration date of the invitation
        public bool IsUsed { get; set; } // Indicates if the invitation has been used
        public DateTime? UsedAt { get; set; } // Indicates when the invitation was used
        public Guid CreatedBy { get; set; } // User who created the invitation
        public DateTime CreatedAt { get; set; } // Creation date of the invitation
        
        // Navigation properties
        public School School { get; set; } = null!;
        public AppUser CreatedByUser { get; set; } = null!;
    }
}
