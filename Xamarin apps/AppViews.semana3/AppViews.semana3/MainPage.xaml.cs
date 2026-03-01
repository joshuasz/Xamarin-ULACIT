using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace AppViews.semana3
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void btnSimular_Clicked(object sender, EventArgs e)
        {
            progress.ProgressTo(0.75, 250, Easing.Linear);
        }

        private void SearchBar_SearchButtonPressed(object sender, EventArgs e)
        {
            DisplayAlert("Buscar", "Buscando....", "Ok");
        }

        private void SearchBar_TextChanged(object sender, TextChangedEventArgs e)
        {
            DisplayAlert("Texto Seleccionado", $"El valor anterior es {e.OldTextValue} | El valor nuevo es {e.NewTextValue}", "Ok");
        }

        private void slider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            lblDisplaySlider.Text = slider.Value.ToString();
        }

        private void stepper_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            lblDisplayStepper.Text = stepper.Value.ToString();
        }

        private void Switch_Toggled(object sender, ToggledEventArgs e)
        {
            DisplayAlert("Switch", e.Value.ToString(), "Ok");
        }
    }
}
