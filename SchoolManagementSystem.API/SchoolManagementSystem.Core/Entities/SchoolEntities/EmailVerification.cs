using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.SchoolEntities
{
    public class EmailVerification
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string?PhoneNumber { get; set; }
        public string OTP { get; set; }
        public DateTime Expiry {  get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
