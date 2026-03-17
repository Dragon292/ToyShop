using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using ToyShop.View;
using ToyShop.Services;
using ToyShop.ViewModel.Base;
using System.Windows;

namespace ToyShop.ViewModel
{
    public partial class MainViewModel: BaseViewModel
    {
        private readonly Stack<BaseViewModel> _story = new();
        private readonly IServiceProvider _provider;

        public UserContext UserContext { get; set; }

        public override string Title => "Окно магазина";

        [ObservableProperty] private BaseViewModel _currentView;

        public MainViewModel()
        {

        }


        public MainViewModel( IServiceProvider provider, UserContext userContext)
        {
            _provider = provider;
            UserContext = userContext;
            CurrentView = _provider.GetRequiredService<StoreViewModel>();
            
        }

        [RelayCommand]
        private async Task Logout()
        {
            var window = new AuthorizationWindow() { DataContext = _provider.GetRequiredService<AuthViewModel>() };
            Application.Current.MainWindow.Close();
            Application.Current.MainWindow = window;
            window.Show();
        }

        [RelayCommand]
        private void NavigateToStore()
        {
            if (CurrentView is StoreViewModel) return;

            _story.Push(CurrentView);
            CurrentView = _provider.GetRequiredService<StoreViewModel>();
            BackCommand.NotifyCanExecuteChanged();
        }

        private bool CanNavigateToOrder()
        {
            if(UserContext?.CurrentUser == null) return false;
            return UserContext.CurrentUser.IsAdmin || UserContext.CurrentUser.IsManager;
        }

        [RelayCommand(CanExecute = nameof(CanNavigateToOrder))]
        private void NavigateToOrder()
        {
            if (CurrentView is OrderViewModel) return;
            _story.Push(CurrentView);
            CurrentView = _provider.GetRequiredService<OrderViewModel>();
            BackCommand.NotifyCanExecuteChanged();
        }

        private bool CanBack() => _story.Count > 0;
        [RelayCommand(CanExecute =nameof(CanBack))]
        private void Back()
        {
            if(_story.Count > 0)
                CurrentView = _story.Pop();
            BackCommand.NotifyCanExecuteChanged();
        }
    }
}
