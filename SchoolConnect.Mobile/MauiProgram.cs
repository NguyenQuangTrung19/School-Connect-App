using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;
using SchoolConnect.Mobile.Services;
using SchoolConnect.Mobile.ViewModels;
using SchoolConnect.Mobile.Views;
using System.Net.Http;

// --- THÊM CÁC USING CHO WINDOWS ---
#if WINDOWS
using Microsoft.UI;
using WinRT.Interop; // Quan trọng: Thêm using này
#endif

namespace SchoolConnect.Mobile
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("Font Awesome 7 Free-Solid-900.otf", "FontAwesomeSolid");
                })
                // --- BẮT ĐẦU ĐOẠN CODE ĐÃ SỬA LỖI HOÀN CHỈNH ---
                .ConfigureLifecycleEvents(events =>
                {
#if WINDOWS
                    events.AddWindows(windows => windows
                        .OnWindowCreated(window =>
                        {
                            var windowHandle = WindowNative.GetWindowHandle(window);
                            var windowId = Win32Interop.GetWindowIdFromWindow(windowHandle);
                            var appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);

                            if (appWindow.Presenter is Microsoft.UI.Windowing.OverlappedPresenter presenter)
                            {
                                presenter.Maximize();
                            }
                        }));
#endif
                });
            // --- KẾT THÚC ĐOẠN CODE ĐÃ SỬA LỖI ---

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // ... (Phần đăng ký Dependency Injection của bạn giữ nguyên) ...
            var handler = new HttpClientHandler();
#if DEBUG
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
#endif
            var httpClient = new HttpClient(handler);

            builder.Services.AddSingleton(httpClient);
            builder.Services.AddSingleton<AuthService>();

            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<LoginPage>();

            builder.Services.AddTransient<AdminDashboardPage>();
            builder.Services.AddTransient<AdminDashboardViewModel>();
            builder.Services.AddTransient<TeacherDashboardPage>();
            builder.Services.AddTransient<StudentParentDashboardPage>();

            return builder.Build();
        }
    }
}

