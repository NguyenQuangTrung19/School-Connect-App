using SchoolConnect.Mobile.ViewModels;

namespace SchoolConnect.Mobile.Views;

public partial class AdminDashboardPage : ContentPage
{
    public AdminDashboardPage(AdminDashboardViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;

        // Lắng nghe sự kiện ToggleMenu từ ViewModel
        vm.MenuToggled += OnMenuToggled;
    }

    private async Task OnMenuToggled(bool isCollapsed)
    {
        // Animation co/giãn menu
        double targetWidth = isCollapsed ? 100 : 280;

        await MenuBorder.WidthRequestTo(targetWidth, 250, Easing.CubicInOut);
    }
}

// Extension để animate WidthRequest
public static class ViewExtensions
{
    public static async Task WidthRequestTo(this VisualElement element, double newWidth, uint length, Easing easing)
    {
        double startingWidth = element.WidthRequest;
        await element.AnimateAsync("WidthRequestTo", d => element.WidthRequest = d, startingWidth, newWidth, length, easing);
    }

    private static Task AnimateAsync(this VisualElement element, string name,
                                     Action<double> callback, double start, double end,
                                     uint length, Easing easing)
    {
        TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();

        element.Animate(name, callback, start, end, length: length, easing: easing,
            finished: (v, c) => tcs.SetResult(true));

        return tcs.Task;
    }
}
