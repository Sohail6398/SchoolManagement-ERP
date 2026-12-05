using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.ViewModels.Responses
{
    public class LoginResponse
    {
        public string AccessToken { get; set; }      // JWT Token
        public string RefreshToken { get; set; }
        public Guid SchoolId { get; set; }
        public string SchoolName { get; set; }
        public string Role { get; set; }
        public List<string> Permissions { get; set; }
        public UserViewModel User { get; set; }
    }
}
