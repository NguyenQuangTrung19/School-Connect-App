using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

// Đặt biệt danh "MyMenuItem" cho lớp MenuItem của chúng ta
using MyMenuItem = SchoolConnect.Mobile.Models.MenuItem;

namespace SchoolConnect.Mobile.ViewModels
{
    public partial class AdminDashboardViewModel : ObservableObject
    {
        private const string CollapseIcon = "\u276E"; // ❮
        private const string ExpandIcon = "\u276F";   // ❯

        [ObservableProperty]
        private bool isMenuCollapsed = false;

        [ObservableProperty]
        private string toggleMenuIcon = CollapseIcon;

        public event Func<bool, Task> MenuToggled;

        public ObservableCollection<MyMenuItem> MenuItems { get; set; }

        public AdminDashboardViewModel()
        {
            MenuItems = new ObservableCollection<MyMenuItem>
            {
                new MyMenuItem { Title = "Dashboard", IconGlyph = "\uf0e4" },
                new MyMenuItem { Title = "Giáo viên", IconGlyph = "\uf522" },
                new MyMenuItem { Title = "Học sinh", IconGlyph = "\uf19d" },
                new MyMenuItem { Title = "Lớp", IconGlyph = "\uf51c" },
                new MyMenuItem { Title = "Bài đăng", IconGlyph = "\uf0f6" },
                new MyMenuItem { Title = "Cài đặt", IconGlyph = "\uf013" }
            };
        }

        [RelayCommand]
        private async Task ToggleMenu()
        {
            IsMenuCollapsed = !IsMenuCollapsed;
            ToggleMenuIcon = IsMenuCollapsed ? ExpandIcon : CollapseIcon;

            if (MenuToggled != null)
                await MenuToggled.Invoke(IsMenuCollapsed);
        }

        [RelayCommand]
        private async Task NavigateTo(MyMenuItem selectedItem)
        {
            if (selectedItem == null) return;
            await Shell.Current.DisplayAlert("Điều hướng", $"Bạn đã chọn: {selectedItem.Title}", "OK");
        }

        [RelayCommand]
        private async Task ViewProfile()
        {
            await Shell.Current.DisplayAlert("Thông tin", "Xem thông tin Admin.", "OK");
        }
    }
}
