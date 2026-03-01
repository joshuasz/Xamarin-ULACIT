using ContactosApp.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace ContactosApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            //base.OnAppearing();
            //this.BindingContext = new MainPageViewModel(Navigation);
            if (this.BindingContext == null)
            {
                this.BindingContext = new MainPageViewModel(Navigation);
            }
        }
    }
}
