using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using ToyShop.Model;
using ToyShop.Data;
using ToyShop.Services;
using ToyShop.ViewModel.Base;

namespace ToyShop.ViewModel
{
    public partial class StoreViewModel : BaseViewModel
    {
        public UserContext UserContext { get; set; }
        private readonly AppDbContext _db;

        [ObservableProperty]
        public bool _filterVisibility;

        [ObservableProperty]
        public bool _btnVisibility;

        public ObservableCollection<Tovar> Tovars { get; set; } = [];

        public override string Title => "Магазин";

       

        public StoreViewModel(UserContext userContext, AppDbContext db)
        {
            UserContext = userContext;
            _db = db;

            var tovars = _db.Tovars.ToList();

            Tovars.Clear();
            foreach(var item in tovars)
            {
                if (string.IsNullOrEmpty(item.FotoTov))
                    item.FotoTov = "Resourses/Images/picture.png";
                Tovars.Add(item);
            }

            if(UserContext.CurrentUser == null)
            {
                FilterVisibility = false;
                BtnVisibility = false;
                return;
            }

            FilterVisibility = userContext.CurrentUser.IsManager || userContext.CurrentUser.IsAdmin;
            BtnVisibility = userContext.CurrentUser.IsAdmin;



        }
        public StoreViewModel()
        {

        }
    }
}
