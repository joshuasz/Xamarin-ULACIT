using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace AppViews.semana2
{
    public partial class MainPage : ContentPage
    {


        public MainPage()
        {
            InitializeComponent();

            dtp.Date = DateTime.Now;
            dtp.MinimumDate = new DateTime(2023,1,1);
            dtp.MaximumDate = new DateTime(2023, 12, 31);
            dtp.DateSelected += Dtp_DateSelected;

            editor.Completed += Editor_Completed;
            editor.TextChanged += Editor_TextChanged;
        }

        private void Editor_TextChanged(object sender, TextChangedEventArgs e)
        {
            DisplayAlert("Alerta", e.NewTextValue, "Ok");
        }


        private void Editor_Completed(object sender, EventArgs e)
        {
            DisplayAlert("Titulo alerta","Esto es un mensaje de alerta","Ok");
        }

        private void Dtp_DateSelected(object sender, DateChangedEventArgs e)
        {
            DisplayAlert("Alerta", e.NewDate.ToString() , "Ok");
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            DisplayAlert("Titulo alerta","Esto es un mensaje de alerta","Ok");
        }

        private void picker_SelectedIndexChanged(object sender, EventArgs e)
        {
            var elementoSeleccionado = picker.SelectedItem as String;
            DisplayAlert("Alerta", elementoSeleccionado, "Ok");
        }
    }
}
