using System;
using System.Collections.Generic;
using calculadoraSalarial.Model;
using calculadoraSalarial.ViewModel;

using Xamarin.Forms;

using Xamarin.Forms.Xaml;

namespace calculadoraSalarial.View
{
    
    public partial class CalculadoraPage : ContentPage
    {
        public CalculadoraPage()
        {
            InitializeComponent();
            BindingContext = new MainPageViewModel(this);
        }
    }
}