using System;
using CommunityToolkit.Mvvm;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ToyShop.ViewModel.Base
{
    public abstract class BaseViewModel : ObservableValidator
    {
        public abstract string Title { get; }
    }
}
