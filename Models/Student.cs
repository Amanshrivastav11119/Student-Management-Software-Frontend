using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Frontend.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Enter Name")]
        public string Name { get; set; }

        [Required]
        public int Age { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        public string? Address { get; set; }

        [Required]
        public string State { get; set; }

        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be 10 digits")]
        public string PhoneNumber { get; set; }

        public string Subjects { get; set; }
        public string? Photos { get; set; }

        public IFormFile? PhotoFile { get; set; }
    }
}
