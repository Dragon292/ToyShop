using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;
using ToyShop.Data;
using ToyShop.Services;
using ToyShop.View;
using ToyShop.ViewModel;

namespace ToyShop
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            var services = new ServiceCollection();

            services.AddSingleton<UserContext>();
            services.AddDbContext<AppDbContext>();

            services.AddTransient<MainViewModel>();
            services.AddTransient<OrderViewModel>();
            services.AddTransient<StoreViewModel>();
            services.AddTransient<AuthViewModel>();


            var provider = services.BuildServiceProvider();

            var authWindow = new AuthorizationWindow() { DataContext = provider.GetRequiredService<AuthViewModel>() };
            MainWindow = authWindow;
            authWindow.Show();
        }
    }

}   
