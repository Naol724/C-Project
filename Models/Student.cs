using System.ComponentModel.DataAnnotations;

namespace HULibraryMvc.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Student ID is required.")]
        [Display(Name = "Student ID")]
        public string StudentId { get; set; } = "";

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = "";

        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = "";

        [Required(ErrorMessage = "Department is required.")]
        public string Department { get; set; } = "";

        [Required(ErrorMessage = "Year is required.")]
        [Range(1, 6, ErrorMessage = "Year must be between 1 and 6.")]
        public int Year { get; set; }

        public string Gender { get; set; } = "";

        public string Address { get; set; } = "";
    }
}
