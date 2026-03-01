using ContactosApp.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace ContactosApp.ViewModel
{
    public class ContactoViewViewModel
    {
        public Command salvarContactoCommand { get; set; }
        public Contacto nuevoAnimal { get; set; }

        private INavigation Navigation;

        public ContactoViewViewModel(INavigation navigation)
        {
            nuevoAnimal = new Contacto();
            salvarContactoCommand = new Command(async () => await SalvarContacto());
            Navigation = navigation;
        }

        public ContactoViewViewModel(INavigation navigation, Contacto contacto)
        {
            nuevoAnimal = contacto;
            salvarContactoCommand = new Command(async () => await SalvarContacto());
            Navigation = navigation;
        }

        public async Task SalvarContacto()
        {
            await App.DataBase.SaveItemAsync(nuevoAnimal);
            await Navigation.PopToRootAsync();
        }
    }
}
