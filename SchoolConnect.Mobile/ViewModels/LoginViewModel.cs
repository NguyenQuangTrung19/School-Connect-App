using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolConnect.Mobile.Services;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using SchoolConnect.Mobile.Views;

namespace SchoolConnect.Mobile.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private const string EyeClosedIcon = "\uf070";
        private const string EyeOpenIcon = "\uf06e";

        // --- BẮT ĐẦU PHẦN CODE BỊ THIẾU ---

        [ObservableProperty]
        private bool _isPasswordVisible = false;

        [ObservableProperty]
        private string _passwordIcon = EyeClosedIcon;

        [ObservableProperty]
        private string _email;

        [ObservableProperty]
        private string _password;

        [ObservableProperty]
        private bool _isBusy = false;

        private readonly AuthService _authService;

        public LoginViewModel(AuthService authService)
        {
            _authService = authService;
        }

        [RelayCommand]
        private async Task LoginAsync()
        {
            if (IsBusy || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
                return;

            try
            {
                IsBusy = true;
                var token = await _authService.LoginAsync(Email, Password);

                if (!string.IsNullOrEmpty(token))
                {
                    await SecureStorage.Default.SetAsync("auth_token", token);

                    var handler = new JwtSecurityTokenHandler();
                    var jwtToken = handler.ReadJwtToken(token);
                    var role = jwtToken.Claims.FirstOrDefault(claim => claim.Type == ClaimTypes.Role)?.Value;

                    string destinationRoute = role switch
                    {
                        "Admin" => nameof(AdminDashboardPage),
                        "Teacher" => nameof(TeacherDashboardPage),
                        "StudentParent" => nameof(StudentParentDashboardPage),
                        _ => ""
                    };

                    if (!string.IsNullOrEmpty(destinationRoute))
                    {
                        // Dùng MainThread để đảm bảo việc điều hướng luôn chạy trên luồng UI
                        await MainThread.InvokeOnMainThreadAsync(async () =>
                        {
                            await Shell.Current.GoToAsync(destinationRoute);
                        });
                    }
                    else
                    {
                        await Shell.Current.DisplayAlert("Lỗi", "Không thể xác định vai trò của bạn.", "OK");
                    }
                }
                else
                {
                    await Shell.Current.DisplayAlert("Đăng nhập thất bại", "Sai tài khoản hoặc mật khẩu.", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", $"Đã xảy ra lỗi: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task ForgotPassword()
        {
            await Shell.Current.DisplayAlert("Thông báo", "Chức năng Quên mật khẩu đang được phát triển.", "OK");
        }

        [RelayCommand]
        private void TogglePasswordVisibility()
        {
            IsPasswordVisible = !IsPasswordVisible;
            PasswordIcon = IsPasswordVisible ? EyeOpenIcon : EyeClosedIcon;
        }
    }
}

