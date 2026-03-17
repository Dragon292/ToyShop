using System;
using System.Collections.Generic;
using System.Configuration;
using CommunityToolkit.Mvvm;
using Microsoft.EntityFrameworkCore;
using System.Text;
using ToyShop.View;
using ToyShop.Data;
using ToyShop.Model;
using ToyShop.Services;
using ToyShop.ViewModel.Base;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;

namespace ToyShop.ViewModel
{
    public partial class AuthViewModel : BaseViewModel
    {
        private readonly UserContext _userContext;
        private readonly IServiceProvider _provider;
        private readonly AppDbContext _db;

        public override string Title => "Авторизация";

        [ObservableProperty] private string _login;

        [ObservableProperty] private string _password;

        public AuthViewModel(UserContext userContext, IServiceProvider provider, AppDbContext db)
        {
            _userContext = userContext;
            _provider = provider;
            _db = db;
            _db.Database.CanConnect();
        }

        [RelayCommand]
        private async Task LoginAsync()
        {
            try
            {
                if(string.IsNullOrEmpty(Login) || string.IsNullOrEmpty(Password))
                {
                    MessageBox.Show("Логин и пароль обязательны", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var user = await _db.Users.FirstOrDefaultAsync(p => p.Login == Login && p.Password == Password);

                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                _userContext.CurrentUser = user;

                MessageBox.Show("Добро пожаловать", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                var window = new MainWindow();
                Application.Current.MainWindow.Close();
                Application.Current.MainWindow = window;
                Application.Current.MainWindow.DataContext = _provider.GetRequiredService<MainViewModel>();

                window.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сервера при авторизации: {ex.Message} ","Ошибка",MessageBoxButton.OK, MessageBoxImage.Error );
            }
        }

        [RelayCommand]
        private void LoginAsGuest()
        {
            MessageBox.Show("Вы успешно вошли как гость", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);

            _userContext.CurrentUser = new();

            var window = new MainWindow();
            Application.Current.MainWindow.Close();
            Application.Current.MainWindow = window;
            Application.Current.MainWindow.DataContext = _provider.GetRequiredService<MainViewModel>();

            window.Show();
        }
    }
}
