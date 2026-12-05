using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Infrastructure.Extensions
{
    public static class ClaimExtensions
    {
        /// <summary>
        /// Gets the UserId from the ClaimsPrincipal.
        /// </summary>
        /// <param name="principal">The current user principal.</param>
        /// <returns>The UserId as a string, or null if not found.</returns>
        public static string GetUserId(this ClaimsPrincipal principal)
        {
            if (principal == null)
            {
                throw new ArgumentNullException(nameof(principal));
            }

            // Checks for both standard JWT claim type ("sub") and SOAP/WS-Identity claim type
            return principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? principal.FindFirst("sub")?.Value!;
        }

        /// <summary>
        /// Gets the UserId parsed as a specific type (e.g., Guid or int).
        /// </summary>
        public static T GetUserId<T>(this ClaimsPrincipal principal) where T : IConvertible
        {
            var value = principal.GetUserId();

            if (string.IsNullOrEmpty(value))
            {
                return default!;
            }

            if (typeof(T) == typeof(Guid))
            {
                return (T)(object)Guid.Parse(value);
            }

            return (T)Convert.ChangeType(value, typeof(T));
        }
    }
}

