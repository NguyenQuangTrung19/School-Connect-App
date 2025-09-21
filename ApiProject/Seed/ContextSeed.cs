// SchoolConnect.Api/Seed/ContextSeed.cs
using Microsoft.AspNetCore.Identity;
using SchoolConnect.Api.Models; // Đảm bảo namespace này khớp

namespace SchoolConnect.Api.Seed // Đảm bảo namespace này khớp
{
    public static class ContextSeed
    {
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            // Tạo các vai trò từ danh sách nếu chúng chưa tồn tại
            string[] roleNames = { "Admin", "Teacher", "StudentParent" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }
        }

        public static async Task SeedSuperAdminAsync(UserManager<ApplicationUser> userManager)
        {
            // Tạo tài khoản Admin mặc định
            var defaultUser = new ApplicationUser
            {
                UserName = "admin@example.com",
                Email = "admin@example.com",
                EmailConfirmed = true,
            };

            // Kiểm tra xem user admin đã tồn tại chưa
            if (await userManager.FindByEmailAsync(defaultUser.Email) == null)
            {
                // Nếu chưa, tạo user mới với mật khẩu được chỉ định
                var result = await userManager.CreateAsync(defaultUser, "Admin@123");

                if (result.Succeeded)
                {
                    // Gán vai trò "Admin" cho user vừa tạo
                    await userManager.AddToRoleAsync(defaultUser, "Admin");
                }
            }
        }
    }
}