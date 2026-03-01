using AppPropina.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace AppPropina
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            this.BindingContext = new MainPageViewModel(this); 
        }



        /*private void btnCalcular_Clicked(object sender, EventArgs e)
        {
            if (int.TryParse(txtTotal.Text, out int total) &&
                int.TryParse(txtPropina.Text, out int propina) &&
                int.TryParse(txtNoPersonas.Text, out int noPersonas))
            {
                var montoPropina = (total * propina) / 100;
                var totalGeneral = total + montoPropina;

                var propinaPorPersona = montoPropina / noPersonas;
                var totalPorPersona = totalGeneral / noPersonas;

                lblPropina.Detail = montoPropina.ToString("C");
                lblTotal.Detail = totalGeneral.ToString("C");
                lblPropinaporPersona.Detail = propinaPorPersona.ToString("C");
                lblTotalPersona.Detail = totalPorPersona.ToString("C");
            }
            else
            {
                DisplayAlert("Error", "Utilizar números por favor", "OK");
            }
        }*/
    }

}
