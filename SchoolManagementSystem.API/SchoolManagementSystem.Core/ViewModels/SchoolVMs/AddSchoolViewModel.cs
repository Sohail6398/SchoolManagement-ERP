using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SchoolManagementSystem.Core.ViewModels.SchoolVMs
{
    public class AddSchoolViewModel
    {
        [Required(ErrorMessage ="School name is required.")]
        public string SchoolName { get; set; }

        [Required(ErrorMessage = "Address 1 is required.")]
        public string AddressLine1 { get; set; }

        [Required(ErrorMessage = "Address 2 is required.")]
        public string AddressLine2 { get; set; }

        [Required(ErrorMessage = "City is required.")]
        public string City { get; set; }

        [Required(ErrorMessage = "State is required.")]
        public string State { get; set; }

        [Required(ErrorMessage = "Postal code is required.")]
        public string PostalCode { get; set; }

        [Required(ErrorMessage = "Country name is required.")]
        public string Country { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Fax number is required.")]
        public string FaxNumber { get; set; }

        [Required(ErrorMessage = "Alternate number is required.")]
        public string AlternatePhoneNumber { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "School Type is required.")]
        public string SchoolType { get; set; } // e.g., Public, Private, Charter

        [Required(ErrorMessage = "School Number is required.")]
        public string SchoolNumber { get; set; }

        [Required(ErrorMessage = "School registration is required.")]
        public string RegistrationNumber { get; set; }

        [Required(ErrorMessage = "Education board is required.")]
        public string EducationBoard { get; set; } // e.g., Board affiliation

        [Required(ErrorMessage = "School logo is required.")]
        public IFormFile SchoolLogo { get; set; }

        [Required(ErrorMessage = "School Category is required.")]
        public string SchoolCategory { get; set; } // e.g., Primary, Secondary, Higher Secondary

        [Required(ErrorMessage = "Esteblished date is required.")]
        public DateTime EstablishedDate { get; set; }

        [Required(ErrorMessage = "GST mumber is required.")]
        public string GSTNumber { get; set; }

        [Required(ErrorMessage = "Pan Number for School is required.")]
        public string PANNumber { get; set; }
        public List<SchoolDocsForCreate> SchoolDocuments { get; set; }
    }
}
