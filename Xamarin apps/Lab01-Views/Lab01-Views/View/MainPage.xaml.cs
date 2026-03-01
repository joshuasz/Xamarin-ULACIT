using Lab01Views.Model;
using Lab01Views.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Lab01_Views
{
    public partial class MainPage : ContentPage
    {
        //private CalcSalarialModel calcSalarialModel;
        public MainPage()
        {
            InitializeComponent();
            this.BindingContext = new MainPageViewModel(this);
        }
    }
}
