using AppPropina.Model;
using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace AppPropina.ViewModel
{
    public class MainPageViewModel
    {
        public PropinaData Propina { get; set; }
        public Command ComandoCalcular { get; set; }

        private Page currentPage;

        public MainPageViewModel(Page currentPage)
        {
            this.currentPage = currentPage;

            Propina = new PropinaData
            {
                Propina = 5,
                NoPersonas = 2
            };
            ComandoCalcular = new Command(CalcularPropina);
        }

        private void CalcularPropina()
        {
            if (Propina != null && Propina.Total > 0 && Propina.Propina > 0 && Propina.NoPersonas > 0)
            {
                Propina.MontoPropina = (Propina.Total * Propina.Propina) / 100;
                Propina.TotalGeneral = Propina.Total + Propina.MontoPropina;
                Propina.PropinaPorPersona = Propina.MontoPropina / Propina.NoPersonas;
                Propina.TotalPorPersona = Propina.TotalGeneral / Propina.NoPersonas;
            }
            else
            {

                currentPage.DisplayAlert("Error", "Los valores deben ser mayores que 0 y no nulos.", "Aceptar");
            }
        }
    }

}

