using SchoolConnect.Mobile.Views;

namespace SchoolConnect.Mobile;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // --- THÊM VÀO ĐÂY: Đăng ký các route điều hướng ---
        Routing.RegisterRoute(nameof(AdminDashboardPage), typeof(AdminDashboardPage));
        Routing.RegisterRoute(nameof(TeacherDashboardPage), typeof(TeacherDashboardPage));
        Routing.RegisterRoute(nameof(StudentParentDashboardPage), typeof(StudentParentDashboardPage));
    }
}