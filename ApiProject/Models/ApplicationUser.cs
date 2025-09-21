using Microsoft.AspNetCore.Identity;

namespace SchoolConnect.Api.Models // Đảm bảo namespace này khớp với project của bạn
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}