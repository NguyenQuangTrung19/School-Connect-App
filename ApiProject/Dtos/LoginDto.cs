// SchoolConnect.Api/DTOs/LoginDto.cs
using System.ComponentModel.DataAnnotations;

namespace SchoolConnect.Api.DTOs
{
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}