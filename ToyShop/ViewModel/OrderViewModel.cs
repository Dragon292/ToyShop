using System;
using System.Collections.Generic;
using System.Text;
using ToyShop.Services;
using ToyShop.ViewModel.Base;
using ToyShop.Model;
using CommunityToolkit.Mvvm;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ToyShop.ViewModel
{
    public partial class OrderViewModel: BaseViewModel
    {
        public UserContext UserContext { get; set; }

        public override string Title => "Заказы";

        [ObservableProperty]
        public bool _btnVisibility;

        [ObservableProperty]
        public bool _listVisibility;

        public OrderViewModel()
        {

        }  
        
        public OrderViewModel(UserContext userContext)
        {
            UserContext = userContext;
        }
    }
}
